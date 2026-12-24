using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var library = new Library(new DateOnly(2026, 11, 1), finePerDay: 0.5m);
library.DueSoon += loan =>
    Console.WriteLine($"Уведомление для {loan.Reader.Name}: «{loan.Book.Title}» нужно вернуть до {loan.DueOn:dd.MM.yyyy}.");

var book = new Book(1, "Мастер и Маргарита");
var firstReader = new Reader(1, "Анна");
var nextReader = new Reader(2, "Иван");
Loan loan = library.Lend(book, firstReader, 7);
Console.WriteLine($"{firstReader.Name} получил(а) «{book.Title}» до {loan.DueOn:dd.MM.yyyy}.");
library.ExtendLoan(loan, 2);
Console.WriteLine($"Выдача продлена до {loan.DueOn:dd.MM.yyyy}.");
Reservation reservation = library.Reserve(book, nextReader);
Console.WriteLine($"Читатель {reservation.Reader.Name} зарезервировал выданную книгу «{reservation.Book.Title}».");

library.AdvanceDate(new DateOnly(2026, 11, 8));
library.AdvanceDate(new DateOnly(2026, 11, 13));
Fine? fine = library.ReturnBook(loan);
if (fine is not null)
    Console.WriteLine($"Книга возвращена. Просрочка: {fine.DaysLate} дн. Штраф: {fine.Amount:F2} BYN.");

Review review = library.AddReview(book, firstReader, 5, "Хочу перечитать.");
Console.WriteLine($"Отзыв читателя {review.Reader.Name}: {review.Rating}/5. {review.Text}");
Loan nextLoan = library.Lend(book, nextReader, 7);
Console.WriteLine($"Книга выдана по резерву читателю {nextLoan.Reader.Name} до {nextLoan.DueOn:dd.MM.yyyy}.");

sealed record Book(int Id, string Title);
sealed record Reader(int Id, string Name);
sealed record Fine(Loan Loan, int DaysLate, decimal Amount);
sealed record Reservation(Book Book, Reader Reader, DateOnly PlacedOn);
sealed record Review(Book Book, Reader Reader, int Rating, string Text);

sealed class Loan(Book book, Reader reader, DateOnly borrowedOn, DateOnly dueOn)
{
    public Book Book { get; } = book;
    public Reader Reader { get; } = reader;
    public DateOnly BorrowedOn { get; } = borrowedOn;
    public DateOnly DueOn { get; private set; } = dueOn;
    public DateOnly? ReturnedOn { get; private set; }

    internal void Extend(int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);
        DueOn = DueOn.AddDays(days);
    }

    internal Fine? Return(DateOnly date, decimal finePerDay)
    {
        ReturnedOn = date;
        int days = date.DayNumber - DueOn.DayNumber;
        return days > 0 ? new Fine(this, days, days * finePerDay) : null;
    }
}

sealed class Library
{
    private readonly List<Loan> _loans = [];
    private readonly List<Reservation> _reservations = [];
    private readonly List<Review> _reviews = [];
    private readonly HashSet<(Loan Loan, DateOnly DueOn)> _notified = [];
    private readonly decimal _finePerDay;
    private const int ReminderDays = 3;

    public DateOnly Today { get; private set; }
    public IReadOnlyList<Review> Reviews => _reviews.AsReadOnly();
    public event Action<Loan>? DueSoon;

    public Library(DateOnly today, decimal finePerDay)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(finePerDay);
        Today = today;
        _finePerDay = finePerDay;
    }

    public Loan Lend(Book book, Reader reader, int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);
        if (FindActiveLoan(book) is not null)
            throw new InvalidOperationException("Книга уже выдана.");
        Reservation? nextReservation = _reservations.Find(reservation => reservation.Book.Id == book.Id);
        if (nextReservation is not null && nextReservation.Reader.Id != reader.Id)
            throw new InvalidOperationException("Книга зарезервирована другим читателем.");

        var loan = new Loan(book, reader, Today, Today.AddDays(days));
        _loans.Add(loan);
        if (nextReservation is not null)
            _reservations.Remove(nextReservation);
        return loan;
    }

    public Reservation Reserve(Book book, Reader reader)
    {
        Loan active = FindActiveLoan(book) ?? throw new InvalidOperationException("Свободную книгу можно взять сразу.");
        if (active.Reader.Id == reader.Id ||
            _reservations.Exists(reservation => reservation.Book.Id == book.Id && reservation.Reader.Id == reader.Id))
            throw new InvalidOperationException("Читатель уже взял или зарезервировал книгу.");

        var reservation = new Reservation(book, reader, Today);
        _reservations.Add(reservation);
        return reservation;
    }

    public void ExtendLoan(Loan loan, int days)
    {
        CheckActive(loan);
        if (loan.DueOn < Today || _reservations.Exists(reservation => reservation.Book.Id == loan.Book.Id))
            throw new InvalidOperationException("Просроченную или зарезервированную книгу нельзя продлить.");
        loan.Extend(days);
    }

    public Fine? ReturnBook(Loan loan)
    {
        CheckActive(loan);
        return loan.Return(Today, _finePerDay);
    }

    public Review AddReview(Book book, Reader reader, int rating, string text)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rating, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rating, 5);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (!_loans.Exists(loan => loan.Book.Id == book.Id && loan.Reader.Id == reader.Id))
            throw new InvalidOperationException("Отзыв может оставить читатель, бравший эту книгу.");

        var review = new Review(book, reader, rating, text);
        _reviews.Add(review);
        return review;
    }

    public void AdvanceDate(DateOnly newDate)
    {
        if (newDate < Today)
            throw new ArgumentOutOfRangeException(nameof(newDate));
        Today = newDate;
        foreach (Loan loan in _loans)
        {
            if (loan.ReturnedOn is not null)
                continue;

            int daysUntilDue = loan.DueOn.DayNumber - Today.DayNumber;
            if (daysUntilDue is >= 0 and <= ReminderDays && _notified.Add((loan, loan.DueOn)))
                DueSoon?.Invoke(loan);
        }
    }

    private Loan? FindActiveLoan(Book book) => _loans.Find(loan => loan.Book.Id == book.Id && loan.ReturnedOn is null);

    private void CheckActive(Loan loan)
    {
        if (loan.ReturnedOn is not null || !_loans.Contains(loan))
            throw new InvalidOperationException("Выдача закрыта или не найдена.");
    }
}
