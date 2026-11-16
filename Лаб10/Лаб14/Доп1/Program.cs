using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

public sealed record Product(int Id, string Name, string Category, decimal Price);

public sealed record Customer(int Id, string Name, string City);

public sealed record Sale(int Id, int ProductId, int CustomerId, DateTime Date, int Quantity);

public sealed record SaleDetail(Sale Sale, Product Product, Customer Customer)
{
    public decimal Total => Product.Price * Sale.Quantity;
}

public sealed record ProductRank(Product Product, int SalesCount, int UnitsSold, decimal Revenue);

public sealed record CustomerSpending(Customer Customer, int Purchases, decimal Total);

public sealed record MonthlyStat(int Year, int Month, int SalesCount, decimal Revenue, decimal Cumulative);

public sealed record CustomerCheck(Customer Customer, int Purchases, decimal AverageCheck);

public sealed class SalesAnalyzer
{
    private readonly IReadOnlyList<Product> _products;
    private readonly IReadOnlyList<Customer> _customers;
    private readonly IReadOnlyList<SaleDetail> _details;

    public SalesAnalyzer(IEnumerable<Product> products, IEnumerable<Customer> customers, IEnumerable<Sale> sales)
    {
        if (products == null) throw new ArgumentNullException(nameof(products));
        if (customers == null) throw new ArgumentNullException(nameof(customers));
        if (sales == null) throw new ArgumentNullException(nameof(sales));

        _products = products.ToList();
        _customers = customers.ToList();
        List<Sale> saleList = sales.ToList();

        Validate(saleList);

        _details = (from s in saleList
                    join p in _products on s.ProductId equals p.Id
                    join c in _customers on s.CustomerId equals c.Id
                    orderby s.Date, s.Id
                    select new SaleDetail(s, p, c)).ToList();
    }

    public IReadOnlyList<ProductRank> TopProducts(int count)
    {
        return _details
            .GroupBy(d => d.Product.Id)
            .Select(g => new ProductRank(
                g.First().Product,
                g.Count(),
                g.Sum(d => d.Sale.Quantity),
                g.Sum(d => d.Total)))
            .OrderByDescending(r => r.SalesCount)
            .ThenByDescending(r => r.UnitsSold)
            .ThenBy(r => r.Product.Name)
            .Take(count)
            .ToList();
    }

    public CustomerSpending MostProfitableCustomer()
    {
        return _details
            .GroupBy(d => d.Customer.Id)
            .Select(g => new CustomerSpending(
                g.First().Customer,
                g.Count(),
                g.Sum(d => d.Total)))
            .OrderByDescending(c => c.Total)
            .ThenBy(c => c.Customer.Name)
            .FirstOrDefault();
    }

    public IReadOnlyList<MonthlyStat> MonthlyStatistics()
    {
        var months = _details
            .GroupBy(d => new { d.Sale.Date.Year, d.Sale.Date.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Revenue = g.Sum(d => d.Total)
            })
            .ToList();

        return months
            .Select((m, i) => new MonthlyStat(
                m.Year,
                m.Month,
                m.Count,
                m.Revenue,
                months.Take(i + 1).Sum(x => x.Revenue)))
            .ToList();
    }

    public IReadOnlyList<Product> NeverSoldProducts()
    {
        return (from p in _products
                join d in _details on p.Id equals d.Product.Id into sold
                where !sold.Any()
                orderby p.Category, p.Name
                select p).ToList();
    }

    public IReadOnlyList<CustomerCheck> AverageChecks()
    {
        return (from c in _customers
                join d in _details on c.Id equals d.Customer.Id into purchases
                select new CustomerCheck(
                    c,
                    purchases.Count(),
                    purchases.Any() ? purchases.Average(d => d.Total) : 0m))
            .OrderByDescending(x => x.AverageCheck)
            .ThenBy(x => x.Customer.Name)
            .ToList();
    }

    private void Validate(IEnumerable<Sale> sales)
    {
        HashSet<int> productIds = _products.Select(p => p.Id).ToHashSet();
        HashSet<int> customerIds = _customers.Select(c => c.Id).ToHashSet();

        if (_products.Count != productIds.Count)
            throw new ArgumentException("Идентификаторы товаров должны быть уникальными.");

        if (_customers.Count != customerIds.Count)
            throw new ArgumentException("Идентификаторы клиентов должны быть уникальными.");

        Sale broken = sales.FirstOrDefault(s =>
            !productIds.Contains(s.ProductId) ||
            !customerIds.Contains(s.CustomerId) ||
            s.Quantity <= 0);

        if (broken != null)
            throw new ArgumentException($"Некорректная продажа с Id = {broken.Id}.");
    }
}

public static class ConsoleReport
{
    private static readonly string[] MonthNames =
    {
        "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
        "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
    };

    public static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine(text);
        Console.WriteLine(new string('=', text.Length));
    }

    public static void TopProducts(IEnumerable<ProductRank> ranks)
    {
        string header = $"{"№",2}  {"Товар".PadRight(30)} {"Продаж",7} {"Штук",6} {"Выручка",12}";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        int i = 0;
        foreach (ProductRank r in ranks)
        {
            i++;
            Console.WriteLine($"{i,2}  {r.Product.Name.PadRight(30)} {r.SalesCount,7} {r.UnitsSold,6} {r.Revenue,12:F2}");
        }
    }

    public static void MostProfitable(CustomerSpending c)
    {
        if (c == null)
        {
            Console.WriteLine("Продаж нет.");
            return;
        }

        Console.WriteLine($"Клиент:   {c.Customer.Name} ({c.Customer.City})");
        Console.WriteLine($"Покупок:  {c.Purchases}");
        Console.WriteLine($"Сумма:    {c.Total:F2}");
    }

    public static void Monthly(IEnumerable<MonthlyStat> stats)
    {
        string header = $"{"Месяц".PadRight(15)} {"Продаж",7} {"Выручка",12} {"Нарастающим",13}";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (MonthlyStat s in stats)
        {
            string name = $"{MonthNames[s.Month - 1]} {s.Year}";
            Console.WriteLine($"{name.PadRight(15)} {s.SalesCount,7} {s.Revenue,12:F2} {s.Cumulative,13:F2}");
        }
    }

    public static void NeverSold(IReadOnlyList<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Все товары продавались хотя бы раз.");
            return;
        }

        foreach (Product p in products)
        {
            Console.WriteLine($"{p.Name.PadRight(30)} {p.Category.PadRight(12)} {p.Price,10:F2}");
        }
    }

    public static void Checks(IEnumerable<CustomerCheck> checks)
    {
        string header = $"{"Клиент".PadRight(20)} {"Город".PadRight(10)} {"Покупок",8} {"Средний чек",13}";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (CustomerCheck c in checks)
        {
            string avg = c.Purchases == 0 ? "—" : c.AverageCheck.ToString("F2");
            Console.WriteLine($"{c.Customer.Name.PadRight(20)} {c.Customer.City.PadRight(10)} {c.Purchases,8} {avg,13}");
        }
    }
}

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        SalesAnalyzer analyzer = new SalesAnalyzer(CreateProducts(), CreateCustomers(), CreateSales());

        ConsoleReport.Title("1. Топ-5 самых продаваемых товаров (по количеству продаж)");
        ConsoleReport.TopProducts(analyzer.TopProducts(5));

        ConsoleReport.Title("2. Самый прибыльный клиент");
        ConsoleReport.MostProfitable(analyzer.MostProfitableCustomer());

        ConsoleReport.Title("3. Статистика продаж по месяцам с нарастающим итогом");
        ConsoleReport.Monthly(analyzer.MonthlyStatistics());

        ConsoleReport.Title("4. Товары, которые ни разу не продавались");
        ConsoleReport.NeverSold(analyzer.NeverSoldProducts());

        ConsoleReport.Title("5. Средний чек каждого клиента");
        ConsoleReport.Checks(analyzer.AverageChecks());
    }

    private static List<Product> CreateProducts()
    {
        return new List<Product>
        {
            new Product(1, "Ноутбук Lenovo IdeaPad", "Электроника", 1850m),
            new Product(2, "Смартфон Samsung A54", "Электроника", 1200m),
            new Product(3, "Наушники Sony WH-1000", "Электроника", 650m),
            new Product(4, "Клавиатура Logitech K380", "Периферия", 120m),
            new Product(5, "Мышь Logitech MX Master", "Периферия", 260m),
            new Product(6, "Монитор Dell 27\"", "Периферия", 780m),
            new Product(7, "Рюкзак для ноутбука", "Аксессуары", 95m),
            new Product(8, "Веб-камера Logitech C920", "Периферия", 210m),
            new Product(9, "Флешка Kingston 64 ГБ", "Аксессуары", 25m),
            new Product(10, "Внешний SSD Samsung T7", "Электроника", 340m),
            new Product(11, "Умная колонка Яндекс", "Электроника", 190m),
            new Product(12, "Коврик для мыши", "Аксессуары", 18m)
        };
    }

    private static List<Customer> CreateCustomers()
    {
        return new List<Customer>
        {
            new Customer(1, "Иван Петров", "Минск"),
            new Customer(2, "Анна Смирнова", "Гомель"),
            new Customer(3, "Пётр Сидоров", "Брест"),
            new Customer(4, "Мария Иванова", "Минск"),
            new Customer(5, "Ольга Кузнецова", "Гродно"),
            new Customer(6, "Дмитрий Волков", "Витебск"),
            new Customer(7, "Елена Орлова", "Могилёв"),
            new Customer(8, "Сергей Новик", "Минск")
        };
    }

    private static List<Sale> CreateSales()
    {
        return new List<Sale>
        {
            MakeSale(1, 4, 1, "2026-05-03", 2),
            MakeSale(2, 9, 2, "2026-05-07", 5),
            MakeSale(3, 1, 3, "2026-05-15", 1),
            MakeSale(4, 3, 4, "2026-05-21", 1),
            MakeSale(5, 9, 1, "2026-05-28", 3),
            MakeSale(6, 4, 5, "2026-06-02", 1),
            MakeSale(7, 2, 2, "2026-06-09", 1),
            MakeSale(8, 9, 6, "2026-06-14", 4),
            MakeSale(9, 5, 1, "2026-06-18", 2),
            MakeSale(10, 7, 4, "2026-06-25", 1),
            MakeSale(11, 4, 6, "2026-06-30", 2),
            MakeSale(12, 6, 3, "2026-07-04", 2),
            MakeSale(13, 9, 7, "2026-07-08", 2),
            MakeSale(14, 3, 2, "2026-07-12", 1),
            MakeSale(15, 4, 2, "2026-07-19", 1),
            MakeSale(16, 10, 1, "2026-07-23", 2),
            MakeSale(17, 9, 5, "2026-07-27", 6),
            MakeSale(18, 1, 7, "2026-08-02", 1),
            MakeSale(19, 5, 4, "2026-08-06", 1),
            MakeSale(20, 4, 3, "2026-08-11", 3),
            MakeSale(21, 7, 6, "2026-08-15", 2),
            MakeSale(22, 9, 3, "2026-08-20", 2),
            MakeSale(23, 2, 5, "2026-08-24", 2),
            MakeSale(24, 8, 1, "2026-08-29", 1),
            MakeSale(25, 10, 4, "2026-09-03", 1),
            MakeSale(26, 4, 7, "2026-09-08", 1),
            MakeSale(27, 6, 2, "2026-09-13", 1),
            MakeSale(28, 3, 6, "2026-09-18", 1),
            MakeSale(29, 5, 5, "2026-09-22", 1),
            MakeSale(30, 9, 1, "2026-09-27", 10),
            MakeSale(31, 1, 4, "2026-10-05", 1),
            MakeSale(32, 7, 2, "2026-10-09", 3),
            MakeSale(33, 2, 3, "2026-10-14", 1),
            MakeSale(34, 8, 6, "2026-10-20", 1),
            MakeSale(35, 4, 5, "2026-10-26", 2)
        };
    }

    private static Sale MakeSale(int id, int productId, int customerId, string date, int quantity)
    {
        return new Sale(id, productId, customerId,
            DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture), quantity);
    }
}