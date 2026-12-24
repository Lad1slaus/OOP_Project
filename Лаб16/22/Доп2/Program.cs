using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var cart = new Cart(new Customer("Мария", true));
cart.Add(new Product("Блокнот", 12.50m), 3);
cart.Add(new Product("Ручка", 4m), 2);

Discount[] discounts =
[
    new PercentageDiscount(10),
    new FixedDiscount(5),
    new QuantityDiscount(5, 15),
    new LoyaltyDiscount(7)
];
Console.WriteLine($"Покупатель: {cart.Customer.Name}. Количество: {cart.TotalQuantity}.");
Console.WriteLine($"Сумма без скидок: {cart.Subtotal:F2} BYN.");
foreach (Discount discount in discounts)
    Console.WriteLine($"{discount.Name}: {cart.CalculateTotal(discount):F2} BYN.");

Order order = cart.Checkout(discounts);
Payment payment = order.Pay(DateTimeOffset.Now);
Console.WriteLine($"Оформлен заказ №{order.Id}. Скидка: {order.Subtotal - order.Total:F2} BYN.");
Console.WriteLine($"Оплачено {payment.Amount:F2} BYN. Позиции:");
foreach (CartLine line in order.Lines)
    Console.WriteLine($"  {line.Product.Name} × {line.Quantity} — {line.LineTotal:F2} BYN");

sealed record Product(string Name, decimal Price);
sealed record Customer(string Name, bool IsRegular);
sealed record CartLine(Product Product, int Quantity)
{
    public decimal LineTotal => Product.Price * Quantity;
}
sealed record Payment(decimal Amount, DateTimeOffset PaidAt);

sealed class Cart(Customer customer)
{
    private readonly Dictionary<Product, int> _items = [];

    public Customer Customer { get; } = customer;
    public int TotalQuantity => _items.Values.Sum();
    public decimal Subtotal => _items.Sum(item => item.Key.Price * item.Value);

    public void Add(Product product, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(product.Price);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        _items[product] = checked(_items.GetValueOrDefault(product) + quantity);
    }

    public decimal CalculateTotal(params Discount[] discounts)
    {
        int quantity = TotalQuantity;
        decimal total = Subtotal;
        foreach (Discount discount in discounts)
        {
            decimal amount = discount.Calculate(Customer, quantity, total);
            total -= Math.Clamp(amount, 0, total);
        }
        return decimal.Round(total, 2, MidpointRounding.AwayFromZero);
    }

    public Order Checkout(params Discount[] discounts)
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Корзина пуста.");

        CartLine[] lines = _items.Select(item => new CartLine(item.Key, item.Value)).ToArray();
        var order = new Order(Customer, lines, Subtotal, CalculateTotal(discounts));
        _items.Clear();
        return order;
    }
}

sealed class Order(Customer customer, CartLine[] lines, decimal subtotal, decimal total)
{
    public Guid Id { get; } = Guid.NewGuid();
    public Customer Customer { get; } = customer;
    public IReadOnlyList<CartLine> Lines { get; } = Array.AsReadOnly(lines);
    public decimal Subtotal { get; } = subtotal;
    public decimal Total { get; } = total;
    public Payment? Payment { get; private set; }

    public Payment Pay(DateTimeOffset date)
    {
        if (Payment is not null)
            throw new InvalidOperationException("Заказ уже оплачен.");
        Payment = new Payment(Total, date);
        return Payment;
    }
}

abstract class Discount(string name)
{
    public string Name { get; } = name;

    public abstract decimal Calculate(Customer customer, int quantity, decimal amount);

    protected static decimal CheckPercentage(decimal percent) =>
        percent is >= 0 and <= 100 ? percent : throw new ArgumentOutOfRangeException(nameof(percent));
}

sealed class PercentageDiscount(decimal percent) : Discount("Процентная скидка")
{
    public decimal Percent { get; } = CheckPercentage(percent);

    public override decimal Calculate(Customer customer, int quantity, decimal amount) => amount * Percent / 100;
}

sealed class FixedDiscount(decimal value) : Discount("Фиксированная скидка")
{
    public decimal Value { get; } = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));

    public override decimal Calculate(Customer customer, int quantity, decimal amount) => Value;
}

sealed class QuantityDiscount(int threshold, decimal percent) : Discount("Скидка за количество")
{
    public int Threshold { get; } = threshold > 0 ? threshold : throw new ArgumentOutOfRangeException(nameof(threshold));
    public decimal Percent { get; } = CheckPercentage(percent);

    public override decimal Calculate(Customer customer, int quantity, decimal amount) =>
        quantity >= Threshold ? amount * Percent / 100 : 0;
}

sealed class LoyaltyDiscount(decimal percent) : Discount("Скидка постоянному клиенту")
{
    public decimal Percent { get; } = CheckPercentage(percent);

    public override decimal Calculate(Customer customer, int quantity, decimal amount) =>
        customer.IsRegular ? amount * Percent / 100 : 0;
}
