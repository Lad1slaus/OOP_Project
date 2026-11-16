using System;

public abstract class Furniture
{
    private string _material;
    private string _color;
    private decimal _cost;
    private bool _isAssembled; // инкапсулированные данные о сборке

    public string Material
    {
        get { return _material; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Материал не может быть пустым");
            _material = value;
        }
    }

    public string Color
    {
        get { return _color; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Цвет не может быть пустым");
            _color = value;
        }
    }

    public decimal Cost
    {
        get { return _cost; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Стоимость должна быть положительной");
            _cost = value;
        }
    }

    public bool IsAssembled
    {
        get { return _isAssembled; }
        private set { _isAssembled = value; }
    }

    protected Furniture(string material, string color, decimal cost)
    {
        Material = material;
        Color = color;
        Cost = cost;
        IsAssembled = false;
    }


    public abstract void Assemble();

    // защищенный метод, которым пользуются производные классы,
    // чтобы нельзя было собрать уже собранную мебель
    protected void CompleteAssembly()
    {
        if (IsAssembled)
            throw new InvalidOperationException("Мебель уже собрана, повторная сборка невозможна");
        IsAssembled = true;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Материал: {Material}, Цвет: {Color}, Стоимость: {Cost:C}, Собрано: {(IsAssembled ? "да" : "нет")}");
    }
}

public class Table : Furniture
{
    public int LegsCount { get; }

    public Table(string material, string color, decimal cost, int legsCount)
        : base(material, color, cost)
    {
        if (legsCount <= 0)
            throw new ArgumentException("Количество ножек должно быть положительным");
        LegsCount = legsCount;
    }

    public override void Assemble()
    {
        CompleteAssembly();
        Console.WriteLine($"Стол собран: прикручено {LegsCount} ножек(и).");
    }
}

public class Chair : Furniture
{
    public int LegsCount { get; }

    public Chair(string material, string color, decimal cost, int legsCount)
        : base(material, color, cost)
    {
        if (legsCount <= 0)
            throw new ArgumentException("Количество ножек должно быть положительным");
        LegsCount = legsCount;
    }

    public override void Assemble()
    {
        CompleteAssembly();
        Console.WriteLine($"Стул собран: установлено {LegsCount} ножки(и), сиденье закреплено.");
    }
}

public class Wardrobe : Furniture
{
    public int DrawersCount { get; }
    public bool HasDrawers => DrawersCount > 0;

    public Wardrobe(string material, string color, decimal cost, int drawersCount)
        : base(material, color, cost)
    {
        if (drawersCount < 0)
            throw new ArgumentException("Количество ящиков не может быть отрицательным");
        DrawersCount = drawersCount;
    }

    public override void Assemble()
    {
        CompleteAssembly();
        Console.WriteLine($"Шкаф собран: корпус скреплен, {(HasDrawers ? DrawersCount + " ящик(ов) установлено" : "ящиков нет")}, дверцы навешаны.");
    }
}

class Program
{
    static void Main()
    {
        Furniture[] items = new Furniture[]
        {
            new Table("дуб", "коричневый", 850m, 4),
            new Chair("береза", "белый", 220m, 4),
            new Wardrobe("ДСП", "венге", 1500m, 3)
        };

        foreach (var item in items)
        {
            item.DisplayInfo();
            item.Assemble();
            item.DisplayInfo();

            try
            {
                item.Assemble(); // повторная сборка - должно выброситься исключение
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }
}