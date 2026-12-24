using System.Collections.Concurrent;
using System.Numerics;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Введите задачу и число, например: factorial 20, sum 1000 или primes 100.");
Console.WriteLine("Пустая строка завершает приём задач. Пул дождётся выполнения очереди.");

using var queue = new BlockingCollection<(string Operation, int Value)>();
var workers = new Thread[3];
for (int i = 0; i < workers.Length; i++)
{
    workers[i] = new Thread(ProcessQueue);
    workers[i].Start();
}

int submitted = 0;
while (Console.ReadLine() is string line && !string.IsNullOrWhiteSpace(line))
{
    string[] fields = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    if (fields.Length != 2 || !int.TryParse(fields[1], out int value) || !IsSupported(fields[0], value))
    {
        Console.WriteLine("Допустимо: factorial 0..1000, sum 0..2147483647, primes 0..100000.");
        continue;
    }

    queue.Add((fields[0], value));
    submitted++;
}
queue.CompleteAdding();
foreach (Thread worker in workers)
    worker.Join();
Console.WriteLine($"Все рабочие потоки завершены. Выполнено задач: {submitted}.");

void ProcessQueue()
{
    foreach (var (operation, value) in queue.GetConsumingEnumerable())
    {
        string result = operation switch
        {
            "factorial" => Factorial(value).ToString(),
            "sum" => ((long)value * (value + 1L) / 2).ToString(),
            "primes" => string.Join(", ", FindPrimes(value)),
            _ => throw new InvalidOperationException()
        };
        Console.WriteLine($"Поток {Environment.CurrentManagedThreadId}: {operation}({value}) = {result}");
    }
}

static bool IsSupported(string operation, int value) => operation switch
{
    "factorial" => value is >= 0 and <= 1_000,
    "sum" => value >= 0,
    "primes" => value is >= 0 and <= 100_000,
    _ => false
};

static BigInteger Factorial(int number)
{
    BigInteger result = BigInteger.One;
    for (int i = 2; i <= number; i++)
        result *= i;
    return result;
}

static IEnumerable<int> FindPrimes(int limit)
{
    for (int number = 2; number <= limit; number++)
        if (IsPrime(number))
            yield return number;
}

static bool IsPrime(int number)
{
    for (int divisor = 2; divisor * divisor <= number; divisor++)
        if (number % divisor == 0)
            return false;
    return true;
}
