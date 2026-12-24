using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
const int first = 34;
const int last = 38;
var outputLock = new object();

Console.WriteLine("Параллельное вычисление:");
var clock = Stopwatch.StartNew();
var workers = new Thread[last - first + 1];
for (int i = 0; i < workers.Length; i++)
{
    int number = first + i;
    workers[i] = new Thread(() =>
    {
        long value = Fibonacci(number);
        lock (outputLock)
            Console.WriteLine($"F({number}) = {value}");
    });
    workers[i].Start();
}
foreach (Thread worker in workers)
    worker.Join();
clock.Stop();
double parallelTime = clock.Elapsed.TotalMilliseconds;

Console.WriteLine("\nПоследовательное вычисление:");
clock.Restart();
for (int number = first; number <= last; number++)
    Console.WriteLine($"F({number}) = {Fibonacci(number)}");
clock.Stop();

Console.WriteLine($"Параллельно: {parallelTime:F2} мс");
Console.WriteLine($"Последовательно: {clock.Elapsed.TotalMilliseconds:F2} мс");

static long Fibonacci(int number)
{
    if (number < 2)
        return number;
    return Fibonacci(number - 1) + Fibonacci(number - 2);
}
