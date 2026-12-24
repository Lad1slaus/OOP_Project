using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
try
{
    string input = Path.GetFullPath(ReadPath(0, "Текстовый файл: "));
    string report = Path.GetFullPath(ReadPath(1, "Файл отчёта: "));
    if (string.Equals(input, report, StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Укажите отдельный путь для отчёта.");

    using var reader = new StreamReader(input);
    string text = reader.ReadToEnd();
    using var writer = new StreamWriter(report);
    WriteStatistics(text, writer);
    Console.WriteLine($"Отчёт сохранён: {report}");
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

string ReadPath(int index, string prompt)
{
    if (index < args.Length)
        return args[index];
    Console.Write(prompt);
    string? path = Console.ReadLine()?.Trim().Trim('"');
    return string.IsNullOrWhiteSpace(path) ? throw new ArgumentException("Введите путь к файлу.") : path;
}

static void WriteStatistics(string text, TextWriter writer)
{
    int symbols = 0, russian = 0, latin = 0, digits = 0, punctuation = 0, spaces = 0;
    var frequency = new Dictionary<Rune, int>();
    foreach (Rune symbol in text.EnumerateRunes())
    {
        symbols++;
        int upper = Rune.ToUpperInvariant(symbol).Value;
        if (upper is >= 'А' and <= 'Я' or 'Ё') russian++;
        if (upper is >= 'A' and <= 'Z') latin++;
        if (Rune.IsDigit(symbol)) digits++;
        if (Rune.IsPunctuation(symbol)) punctuation++;
        if (Rune.GetUnicodeCategory(symbol) == UnicodeCategory.SpaceSeparator) spaces++;
        if (Rune.IsLetterOrDigit(symbol))
            frequency[symbol] = frequency.GetValueOrDefault(symbol) + 1;
    }

    int lineCount = 0;
    using var reader = new StringReader(text);
    while (reader.ReadLine() is not null)
        lineCount++;

    MatchCollection words = Regex.Matches(text, @"(?:\p{L}\p{M}*)+(?:[-’'](?:\p{L}\p{M}*)+)*");
    (string Word, int Length) shortest = ("—", 0), longest = ("—", 0);
    foreach (Match match in words)
    {
        string word = match.Value;
        int length = word.EnumerateRunes().Count();
        if (shortest.Length == 0 || length < shortest.Length)
            shortest = (word, length);
        if (length > longest.Length)
            longest = (word, length);
    }

    writer.WriteLine($"Символов: {symbols}");
    writer.WriteLine($"Русских букв: {russian}");
    writer.WriteLine($"Латинских букв: {latin}");
    writer.WriteLine($"Цифр: {digits}");
    writer.WriteLine($"Знаков препинания: {punctuation}");
    writer.WriteLine($"Пробелов: {spaces}");
    writer.WriteLine($"Слов: {words.Count}");
    writer.WriteLine($"Строк: {lineCount}");
    writer.WriteLine($"Самое длинное слово: {longest.Word} ({longest.Length})");
    writer.WriteLine($"Самое короткое слово: {shortest.Word} ({shortest.Length})");
    writer.WriteLine("Частота букв и цифр с учётом регистра:");
    foreach (var (symbol, count) in frequency.OrderBy(pair => pair.Key.Value))
        writer.WriteLine($"{symbol}: {count}");
}
