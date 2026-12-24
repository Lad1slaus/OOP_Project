using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
try
{
    string input = ReadPath(0, "Путь к журналу: ");
    string output = ReadPath(1, "Путь к отчёту: ");
    if (string.Equals(input, output, StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Укажите отдельный путь для отчёта.");

    Console.WriteLine("Формат записи: 2026-11-19 16:35:14 [ERROR] Текст сообщения");
    DateOnly? start = ReadDate(2, "Дата с (ГГГГ-ММ-ДД, пусто — без ограничения): ");
    DateOnly? end = ReadDate(3, "Дата по (ГГГГ-ММ-ДД, пусто — без ограничения): ");
    if (start > end)
        throw new ArgumentException("Начальная дата больше конечной.");

    Analyze(input, output, start, end);
    Console.WriteLine($"Отчёт сохранён: {output}");
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or FormatException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

string ReadPath(int index, string prompt)
{
    string? value = index < args.Length ? args[index] : Prompt(prompt);
    if (string.IsNullOrWhiteSpace(value))
        throw new ArgumentException("Введите путь к файлу.");
    return Path.GetFullPath(value);
}

DateOnly? ReadDate(int index, string prompt)
{
    if (args.Length > 0 && index >= args.Length)
        return null;

    string? value = args.Length == 0 ? Prompt(prompt) : args[index];
    return string.IsNullOrWhiteSpace(value)
        ? null
        : DateOnly.ParseExact(value, ["yyyy-MM-dd", "dd.MM.yyyy"], CultureInfo.InvariantCulture);
}

static string? Prompt(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim().Trim('"');
}

static void Analyze(string input, string output, DateOnly? start, DateOnly? end)
{
    const string levels = "TRACE|DEBUG|INFO|WARN(?:ING)?|ERROR|FATAL|CRITICAL";
    var pattern = new Regex($$"""
        ^(?<date>\d{4}-\d{2}-\d{2}|\d{2}\.\d{2}\.\d{4})\s+
         (?<time>\d{2}:\d{2}:\d{2})\s+
         (?:(?<level>\[(?:{{levels}})\]|(?:{{levels}}):?)\s+)?
         (?<message>.+)$
        """, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace);
    string[] dateTimeFormats = ["yyyy-MM-dd HH:mm:ss", "dd.MM.yyyy HH:mm:ss"];
    var counts = new SortedDictionary<string, int>();
    var errors = new Dictionary<string, int>();
    int invalid = 0;

    foreach (string line in File.ReadLines(input))
    {
        Match match = pattern.Match(line);
        string dateTime = $"{match.Groups["date"].Value} {match.Groups["time"].Value}";
        if (!match.Success || !DateTime.TryParseExact(dateTime, dateTimeFormats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var timestamp))
        {
            invalid++;
            continue;
        }
        var date = DateOnly.FromDateTime(timestamp);
        if (date < start || date > end)
            continue;

        string level = match.Groups["level"].Value.Trim('[', ']', ':').ToUpperInvariant() switch
        {
            "" => "UNKNOWN",
            "WARNING" => "WARN",
            var known => known
        };
        counts[level] = counts.GetValueOrDefault(level) + 1;
        if (level is "ERROR" or "FATAL" or "CRITICAL")
        {
            string message = match.Groups["message"].Value.Trim();
            errors[message] = errors.GetValueOrDefault(message) + 1;
        }
    }

    using var writer = new StreamWriter(output);
    writer.WriteLine($"Период (включительно): {start?.ToString("yyyy-MM-dd") ?? "—"} — {end?.ToString("yyyy-MM-dd") ?? "—"}");
    writer.WriteLine($"Записей: {counts.Values.Sum()}");
    writer.WriteLine($"Строк неверного формата: {invalid}");
    writer.WriteLine("Записи по уровням:");
    foreach (var (level, count) in counts)
        writer.WriteLine($"{level}: {count}");
    writer.WriteLine("Самые частые ошибки:");
    foreach (var (message, count) in errors.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key).Take(10))
        writer.WriteLine($"{count} × {message}");
}
