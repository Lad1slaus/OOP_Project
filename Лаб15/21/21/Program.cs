using System.Collections.Concurrent;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
int mainThread = Environment.CurrentManagedThreadId;
const int limit = 750_000;
using var progress = new BlockingCollection<int>();
Task<int> calculation = CountPrimesAsync(limit, progress);

Console.WriteLine($"Подсчёт простых чисел до {limit:N0}");
foreach (int percent in progress.GetConsumingEnumerable())
    Console.WriteLine($"Главный поток {mainThread}: {percent}%");
int count = calculation.GetAwaiter().GetResult();
Console.WriteLine($"Простых чисел: {count:N0}");

static Task<int> CountPrimesAsync(int limit, BlockingCollection<int> progress) =>
    Task.Run(() =>
    {
        try
        {
            const int steps = 20;
            int count = 0;
            int first = 1;
            progress.Add(0);
            for (int step = 1; step <= steps; step++)
            {
                int last = step * limit / steps;
                for (int candidate = first; candidate <= last; candidate++)
                    if (IsPrime(candidate))
                        count++;

                first = last + 1;
                progress.Add(step * 100 / steps);
            }
            return count;
        }
        finally
        {
            progress.CompleteAdding();
        }
    });

static bool IsPrime(int candidate)
{
    if (candidate < 2) return false;
    if (candidate % 2 == 0) return candidate == 2;
    for (int divisor = 3; divisor * divisor <= candidate; divisor += 2)
        if (candidate % divisor == 0)
            return false;
    return true;
}
