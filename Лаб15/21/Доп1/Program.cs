using System.Diagnostics;
using System.Numerics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var totalTime = Stopwatch.StartNew();
Measurement[] results = await Task.WhenAll(
    FactorialAsync(35),
    PowerAsync(7, 36),
    SeriesSumAsync(5_000_000));
totalTime.Stop();

foreach (var result in results)
    Console.WriteLine($"{result.Operation} = {result.Value} ({result.Duration.TotalMilliseconds:F3} мс)");
Console.WriteLine($"Общее время: {totalTime.Elapsed.TotalMilliseconds:F3} мс");

static Task<Measurement> FactorialAsync(int value) => MeasureAsync($"{value}!", () =>
{
    BigInteger result = BigInteger.One;
    for (int factor = 2; factor <= value; factor++)
        result *= factor;
    return result.ToString();
});

static Task<Measurement> PowerAsync(int value, int exponent) =>
    MeasureAsync($"{value}^{exponent}", () => BigInteger.Pow(value, exponent).ToString());

static Task<Measurement> SeriesSumAsync(int terms) => MeasureAsync($"Сумма ряда 1/n, n = 1..{terms}", () =>
{
    double sum = 0;
    for (int n = terms; n >= 1; n--)
        sum += 1.0 / n;
    return sum.ToString("F9");
});

static Task<Measurement> MeasureAsync(string operation, Func<string> calculation) =>
    Task.Run(() =>
    {
        var clock = Stopwatch.StartNew();
        string value = calculation();
        return new Measurement(operation, value, clock.Elapsed);
    });

sealed record Measurement(string Operation, string Value, TimeSpan Duration);
