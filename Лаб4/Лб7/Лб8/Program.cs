using System;
using System.Text;

//статус заказа
enum OrderStatus
{
    New,
    Processing,
    Shipped,
    Delivered
}

//структура заказа
struct Order
{
    public int Number;
    public DateTime Date;
    public decimal Sum;
    public OrderStatus Status;

    public Order(int number, DateTime date, decimal sum)
    {
        Number = number;
        Date = date;
        Sum = sum;

        Status = OrderStatus.New;
    }

    public bool ChangeStatus(OrderStatus newStatus)
    {
        //разрешен только шаг на один статус вперед
        if ((int)newStatus == (int)Status + 1)
        {
            Status = newStatus;
            return true;
        }

        return false;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Заказ {Number} от {Date:dd.MM.yyyy}, сумма: {Sum:F2}, статус: {Status}");
    }
}

enum Month : byte
{
    January = 1,
    February = 2,
    March = 3,
    April = 4,
    May = 5,
    June = 6,
    July = 7,
    August = 8,
    September = 9,
    October = 10,
    November = 11,
    December = 12
}

class Program
{
    static int GetDaysInMonth(int number)
    {
        if (number < 1 || number > 12)
            throw new ArgumentOutOfRangeException(nameof(number), "Номер месяца должен быть от 1 до 12");

        Month month = (Month)number;

        switch (month)
        {
            case Month.February:
                return 28;
            case Month.April:
            case Month.June:
            case Month.September:
            case Month.November:
                return 30;
            default:
                return 31;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(" Задание 1 структура Order\n");

        Order[] orders = new Order[5];
        orders[0] = new Order(101, new DateTime(2024, 3, 1), 150.50m);
        orders[1] = new Order(102, new DateTime(2024, 3, 2), 32.00m);
        orders[2] = new Order(103, new DateTime(2024, 3, 5), 78.99m);
        orders[3] = new Order(104, new DateTime(2024, 3, 7), 45.00m);
        orders[4] = new Order(105, new DateTime(2024, 3, 9), 990.00m);

        orders[0].ChangeStatus(OrderStatus.Processing);
        orders[0].ChangeStatus(OrderStatus.Shipped);
        orders[2].ChangeStatus(OrderStatus.Processing);

        bool ok = orders[1].ChangeStatus(OrderStatus.Delivered);
        Console.WriteLine($"Заказ 102 New  Delivered разрешен? {ok}");

        //возврат назад тоже запрещен
        ok = orders[0].ChangeStatus(OrderStatus.New);
        Console.WriteLine($"Заказ 101 Shipped - New разрешен? {ok}");

        Console.WriteLine("\nВсе заказы:");
        foreach (Order order in orders)
            order.DisplayInfo();

        Console.WriteLine("\nНовые заказы:");
        foreach (Order order in orders)
        {
            if (order.Status == OrderStatus.New)
                order.DisplayInfo();
        }

        Console.WriteLine("\n Задание 2 перечисление Month\n");

        int[] numbers = { 2, 7, 11 };
        foreach (int number in numbers)
        {
            Month month = (Month)number;
            Console.WriteLine($"{month} (номер {number}): {GetDaysInMonth(number)} дн.");
        }

        //проверка некорректного номера
        try
        {
            GetDaysInMonth(13);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Месяца с номером 13 не существует");
        }
    }
}