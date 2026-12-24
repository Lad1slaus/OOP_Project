using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Order[] orders =
[
    new(1, 42.50m, 2),
    new(2, 15.00m, 5),
    new(3, 78.25m, 1),
    new(4, 29.90m, 4),
    new(5, 11.50m, 3),
    new(6, 95.00m, 5),
    new(7, 38.20m, 4),
    new(8, 64.70m, 2),
    new(9, 21.00m, 1),
    new(10, 33.40m, 3)
];

const int maxPriority = 5;
var processed = new int[maxPriority + 1];
var stopwatch = Stopwatch.StartNew();
var ordersByPriority = orders.ToLookup(order => order.Priority);

for (int priority = maxPriority; priority >= 1; priority--)
{
    var group = ordersByPriority[priority];
    Parallel.ForEach(group, _ => Thread.Sleep(10)); // Имитация обработки заказа.
    processed[priority] = group.Count(); // К этому моменту вся группа обработана.
}

stopwatch.Stop();
for (int priority = maxPriority; priority >= 1; priority--)
    Console.WriteLine($"Приоритет {priority}: обработано {processed[priority]}");

Console.WriteLine($"Общее время: {stopwatch.Elapsed.TotalMilliseconds:F2} мс");

readonly struct Order(int id, decimal amount, int priority)
{
    public readonly int Id = id;
    public readonly decimal Amount = amount;
    public readonly int Priority = priority;
}
