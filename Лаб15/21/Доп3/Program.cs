using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

const int taskCount = 4;
int[] iterationCounts = [100_000, 1_000_000, 10_000_000];

foreach (int iterations in iterationCounts)
{
    var stopwatch = Stopwatch.StartNew();
    var tasks = new Task<int>[taskCount];
    int iterationsPerTask = iterations / taskCount;
    int remainder = iterations % taskCount;

    for (int i = 0; i < tasks.Length; i++)
    {
        int samples = iterationsPerTask + (i < remainder ? 1 : 0);
        int seed = i + 1;
        tasks[i] = Task.Run(() => CountInsideCircle(samples, seed));
    }

    int[] hits = await Task.WhenAll(tasks);
    double pi = 4.0 * hits.Sum() / iterations;
    stopwatch.Stop();

    double error = Math.Abs(pi - Math.PI);
    Console.WriteLine($"Итераций: {iterations:N0} | π ≈ {pi:F8} | Погрешность: {error:F8} | Время: {stopwatch.Elapsed.TotalMilliseconds:F2} мс");
}

static int CountInsideCircle(int samples, int seed)
{
    var random = new Random(seed);
    int hits = 0;
    for (int i = 0; i < samples; i++)
    {
        double x = random.NextDouble();
        double y = random.NextDouble();
        if (x * x + y * y <= 1)
            hits++;
    }
    return hits;
}
