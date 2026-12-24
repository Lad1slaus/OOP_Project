using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var now = new DateTime(2026, 11, 19, 12, 0, 0);
var today = DateOnly.FromDateTime(now);
var trainer = new Trainer("Елена");
var subscription = new Subscription(today, today.AddDays(3));
var member = new Member("Алексей", subscription);
var schedule = new Schedule();
var workout = new Workout("Функциональная тренировка", now.AddDays(5), 12, trainer);
schedule.Add(workout);

Console.WriteLine($"Расписание: {workout.Title}, {workout.StartsAt:g}, тренер {workout.Trainer.Name}.");
try
{
    member.Enroll(schedule, workout, now);
}
catch (InvalidOperationException error)
{
    Console.WriteLine($"Запись отклонена: {error.Message}");
}

member.ExtendSubscription(30);
Console.WriteLine($"Абонемент активен по {member.Subscription.ValidUntil:dd.MM.yyyy}.");
member.Enroll(schedule, workout, now);
Console.WriteLine($"Записаны: {string.Join(", ", workout.Participants.Select(person => person.Name))}.");
Console.WriteLine($"Свободно мест: {workout.Capacity - workout.Participants.Count} из {workout.Capacity}.");

sealed class Member(string name, Subscription subscription)
{
    public string Name { get; } = name;
    public Subscription Subscription { get; } = subscription;

    public void Enroll(Schedule schedule, Workout workout, DateTime now) => schedule.Enroll(this, workout, now);

    public void ExtendSubscription(int days) => Subscription.Extend(days);
}

sealed class Trainer(string name)
{
    public string Name { get; } = name;

    public void NotifyEnrollment(Member member, Workout workout) =>
        Console.WriteLine($"Тренеру {Name} отправлено уведомление: {member.Name} записан на «{workout.Title}».");
}

sealed class Workout(string title, DateTime startsAt, int capacity, Trainer trainer)
{
    private readonly List<Member> _participants = [];

    public string Title { get; } = title;
    public DateTime StartsAt { get; } = startsAt;
    public int Capacity { get; } = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
    public Trainer Trainer { get; } = trainer;
    public IReadOnlyList<Member> Participants => _participants.AsReadOnly();

    internal void Reserve(Member member)
    {
        if (_participants.Contains(member))
            throw new InvalidOperationException("Клиент уже записан.");
        if (_participants.Count >= Capacity)
            throw new InvalidOperationException("Свободных мест нет.");
        _participants.Add(member);
    }
}

sealed class Subscription
{
    public DateOnly ValidFrom { get; }
    public DateOnly ValidUntil { get; private set; }

    public Subscription(DateOnly validFrom, DateOnly validUntil)
    {
        if (validUntil < validFrom)
            throw new ArgumentException("Период действия задан неверно.");
        ValidFrom = validFrom;
        ValidUntil = validUntil;
    }

    public bool IsActiveOn(DateOnly date) => date >= ValidFrom && date <= ValidUntil;

    public void Extend(int days)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(days);
        ValidUntil = ValidUntil.AddDays(days);
    }
}

sealed class Schedule
{
    private readonly List<Workout> _workouts = [];
    public IReadOnlyList<Workout> Workouts => _workouts.AsReadOnly();

    public void Add(Workout workout)
    {
        if (_workouts.Contains(workout))
            throw new InvalidOperationException("Тренировка уже есть в расписании.");
        _workouts.Add(workout);
    }

    internal void Enroll(Member member, Workout workout, DateTime now)
    {
        if (!_workouts.Contains(workout) || workout.StartsAt <= now)
            throw new InvalidOperationException("Тренировка недоступна для записи.");

        var workoutDate = DateOnly.FromDateTime(workout.StartsAt);
        if (!member.Subscription.IsActiveOn(workoutDate))
            throw new InvalidOperationException("Абонемент не действует на дату тренировки.");

        workout.Reserve(member);
        workout.Trainer.NotifyEnrollment(member, workout);
    }
}
