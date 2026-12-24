using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var random = new Random(20);
var values = new int[1_000_000];
for (int i = 0; i < values.Length; i++)
    values[i] = random.Next(-10_000, 10_001);

Console.WriteLine("Задание 1. Поиск чисел, кратных 3 и 5");
var clock = Stopwatch.StartNew();
var matches = new bool[values.Length];
Parallel.For(0, values.Length, index => matches[index] = values[index] % 15 == 0);
int[] parallel = values.Where((_, index) => matches[index]).ToArray();
clock.Stop();
double parallelTime = clock.Elapsed.TotalMilliseconds;

clock.Restart();
int[] sequential = Array.FindAll(values, value => value % 15 == 0);
clock.Stop();
if (!sequential.SequenceEqual(parallel))
    throw new InvalidOperationException("Параллельный и последовательный результаты различаются.");

Console.WriteLine($"Найдено: {parallel.Length}. Первые 10: {string.Join(", ", parallel.Take(10))}");
Console.WriteLine($"Parallel.For: {parallelTime:F2} мс, последовательный поиск: {clock.Elapsed.TotalMilliseconds:F2} мс.");

Console.WriteLine("\nЗадание 2. Статистика за один проход");
long sum = 0;
long sumOfSquares = 0;
var sync = new object();
Parallel.For(0, values.Length, () => (Sum: 0L, SumOfSquares: 0L),
    (index, _, local) =>
    {
        long value = values[index];
        return (local.Sum + value, local.SumOfSquares + value * value);
    },
    local =>
    {
        lock (sync)
        {
            sum += local.Sum;
            sumOfSquares += local.SumOfSquares;
        }
    });

double mean = (double)sum / values.Length;
double variance = Math.Max(0, (double)sumOfSquares / values.Length - mean * mean);
Console.WriteLine($"Среднее: {mean:F6}");
Console.WriteLine($"Дисперсия: {variance:F6}");
Console.WriteLine($"Стандартное отклонение: {Math.Sqrt(variance):F6}");

