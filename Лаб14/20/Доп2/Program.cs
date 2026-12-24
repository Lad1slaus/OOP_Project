using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string[] samples = ["Анна", "Текст", "слово", "A1", "level", "параллельно", "утро", "42", "топот", "TPL"];
var random = new Random(20);
var words = new string[1_000_000];
for (int i = 0; i < words.Length; i++)
    words[i] = samples[random.Next(samples.Length)];

var total = new TextStatistics();
var guard = new object();
var clock = Stopwatch.StartNew();
Parallel.ForEach(words, () => new TextStatistics(),
    (word, _, local) =>
    {
        local.Add(word);
        return local;
    },
    local =>
    {
        lock (guard)
            total.Merge(local);
    });
clock.Stop();
Console.WriteLine($"Слов обработано: {words.Length:N0}");
Console.WriteLine($"Начинаются с заглавной буквы: {total.Capitalized:N0}");
Console.WriteLine($"Содержат цифру: {total.WithDigits:N0}");
Console.WriteLine($"Палиндромов: {total.Palindromes:N0}");
Console.WriteLine($"Общая длина: {total.Length:N0}");
Console.WriteLine($"Время анализа: {clock.Elapsed.TotalMilliseconds:F2} мс");

struct TextStatistics
{
    public int Capitalized { get; private set; }
    public int WithDigits { get; private set; }
    public int Palindromes { get; private set; }
    public long Length { get; private set; }

    public void Add(string word)
    {
        if (word.Length == 0)
            return;
        if (char.IsUpper(word[0]))
            Capitalized++;

        if (ContainsDigit(word))
            WithDigits++;
        if (IsPalindrome(word))
            Palindromes++;
        Length += word.Length;
    }

    private static bool ContainsDigit(string word)
    {
        foreach (char character in word)
            if (char.IsDigit(character))
                return true;
        return false;
    }

    private static bool IsPalindrome(string word)
    {
        for (int left = 0, right = word.Length - 1; left < right; left++, right--)
            if (char.ToUpperInvariant(word[left]) != char.ToUpperInvariant(word[right]))
                return false;
        return true;
    }

    public void Merge(TextStatistics other)
    {
        Capitalized += other.Capitalized;
        WithDigits += other.WithDigits;
        Palindromes += other.Palindromes;
        Length += other.Length;
    }
}
