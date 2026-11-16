using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static List<string> SplitIntoWords(string text)
    {
        List<string> result = new List<string>();
        StringBuilder current = new StringBuilder();

        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c) || c == '-' || c == '\'')
            {
                current.Append(char.ToLower(c));
            }
            else if (current.Length > 0)
            {
                result.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            result.Add(current.ToString());
        }

        return result;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Введите текстовое сообщение:");
        string text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Текст не введен.");
            return;
        }

        List<string> words = SplitIntoWords(text);
        Dictionary<string, int> frequency = new Dictionary<string, int>();
        HashSet<string> uniqueWords = new HashSet<string>();
        Queue<string> history = new Queue<string>();

        foreach (string word in words)
        {
            if (frequency.ContainsKey(word))
            {
                frequency[word]++;
            }
            else
            {
                frequency[word] = 1;
            }

            uniqueWords.Add(word);

            history.Enqueue(word);
            if (history.Count > 10)
            {
                history.Dequeue();
            }
        }

        SortedDictionary<string, int> sortedFrequency = new SortedDictionary<string, int>(frequency);

        List<KeyValuePair<string, int>> ranking = new List<KeyValuePair<string, int>>(frequency);
        ranking.Sort((a, b) =>
        {
            int byCount = b.Value.CompareTo(a.Value);
            return byCount != 0 ? byCount : string.CompareOrdinal(a.Key, b.Key);
        });

        Console.WriteLine();
        Console.WriteLine($"Общее количество слов: {words.Count}");
        Console.WriteLine($"Количество уникальных слов: {uniqueWords.Count}");

        Console.WriteLine();
        Console.WriteLine("Топ-10 самых частотных слов:");
        int top = Math.Min(10, ranking.Count);
        for (int i = 0; i < top; i++)
        {
            Console.WriteLine($"{i + 1,2}. {ranking[i].Key,-20} {ranking[i].Value}");
        }

        Console.WriteLine();
        Console.WriteLine("Частоты слов в алфавитном порядке:");
        foreach (KeyValuePair<string, int> pair in sortedFrequency)
        {
            Console.WriteLine($"{pair.Key,-20} {pair.Value}");
        }

        Console.WriteLine();
        Console.WriteLine("Последние слова (история, не более 10):");
        Console.WriteLine(string.Join(", ", history));
    }
}