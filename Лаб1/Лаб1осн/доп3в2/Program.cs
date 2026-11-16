using System;
using System.Collections.Generic;
using System.Linq;

// Класс для всестороннего анализа текстовой строки
class TextAnalyzer
{
    public static (int wordCount, string longestWord,
                   string[] capitalizedWords,
                   Dictionary<char, int> letterStats) Analyze(string text)
    {
        // Разбиваем текст на слова, отсекая знаки препинания
        char[] separators = { ' ', '\t', '\n', '\r',
                               '.', ',', '!', '?', ';', ':', '"', '(', ')', '-' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        int wordCount = words.Length;

        // Самое длинное слово
        string longestWord = "";
        foreach (var word in words)
            if (word.Length > longestWord.Length)
                longestWord = word;

        // Слова, начинающиеся с заглавной буквы
        var capitalized = new List<string>();
        foreach (var word in words)
            if (word.Length > 0 && char.IsUpper(word[0]))
                capitalized.Add(word);

        // Статистика встречаемости букв без учета регистра
        var letterStats = new Dictionary<char, int>();
        foreach (char ch in text.ToLower())
        {
            if (char.IsLetter(ch))
            {
                if (letterStats.ContainsKey(ch))
                    letterStats[ch]++;
                else
                    letterStats[ch] = 1;
            }
        }

        return (wordCount, longestWord, capitalized.ToArray(), letterStats);
    }
}

class Program
{
    static void Main()
    {
        string text = "Привет, Мир! Сегодня Отличная Погода, и мы изучаем " +
                       "Массивы и Кортежи в языке C#.";

        var result = TextAnalyzer.Analyze(text);

        Console.WriteLine($"Текст: \"{text}\"");
        Console.WriteLine($"Количество слов: {result.wordCount}");
        Console.WriteLine($"Самое длинное слово: {result.longestWord}");

        Console.Write("Слова с заглавной буквы: ");
        Console.WriteLine(string.Join(", ", result.capitalizedWords));

        Console.WriteLine("Статистика букв (без учета регистра):");
        foreach (var pair in result.letterStats.OrderBy(p => p.Key))
            Console.WriteLine($"  '{pair.Key}': {pair.Value}");
    }
}