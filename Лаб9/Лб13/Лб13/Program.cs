using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Задание 1");

        HashSet<string> group1 = new HashSet<string>
        {
            "Олег Филин",
            "Влад Кулага",
            "Джордан Фиш",
            "Оливер Сайкс",
            "Владислав Лысеня",
            "Том Хидлстон"
        };

        HashSet<string> group2 = new HashSet<string>
        {
            "Крисс Черулли",
            "Честер Бенингтон",
            "Джаред Падалеки",
            "Дженсен Эклз",
            "Том Хидлстон",
            "Ронни Радке"
        };

        Console.WriteLine("Группа 1: " + string.Join(", ", group1));
        Console.WriteLine("Группа 2: " + string.Join(", ", group2));
        Console.WriteLine();

        HashSet<string> common = new HashSet<string>(group1);
        common.IntersectWith(group2);
        Console.WriteLine("Общие студенты (пересечение): " + string.Join(", ", common));
        Console.WriteLine("Количество: " + common.Count);
        Console.WriteLine();

        HashSet<string> onlyFirst = new HashSet<string>(group1);
        onlyFirst.ExceptWith(group2);
        Console.WriteLine("Студенты только из первой группы: " + string.Join(", ", onlyFirst));
        Console.WriteLine("Количество: " + onlyFirst.Count);
        Console.WriteLine();

        HashSet<string> all = new HashSet<string>(group1);
        all.UnionWith(group2);
        Console.WriteLine("Объединение обеих групп: " + string.Join(", ", all));
        Console.WriteLine("Количество: " + all.Count);

        Console.WriteLine();
        Console.WriteLine("Задание 2");

        DateTime today = DateTime.Today;

        Dictionary<string, DateTime> birthdays = new Dictionary<string, DateTime>
        {
            { "Олег", new DateTime(2006, 3, 14) },
            { "Оливер", new DateTime(2005, today.Month, 8) },
            { "Ронни", new DateTime(2006, 11, 2) },
            { "Влад", new DateTime(2005, today.Month, 25) },
            { "Дженсен", new DateTime(2006, 7, 30) }
        };

        Console.WriteLine("Дни рождения друзей:");
        foreach (KeyValuePair<string, DateTime> friend in birthdays)
            Console.WriteLine("  " + friend.Key + " - " + friend.Value.ToString("dd.MM.yyyy"));

        Console.WriteLine();

        string monthName = CultureInfo.GetCultureInfo("ru-RU").DateTimeFormat.GetMonthName(today.Month);
        Console.WriteLine("Текущий месяц: " + monthName);
        Console.WriteLine("День рождения в текущем месяце:");

        bool found = false;
        foreach (KeyValuePair<string, DateTime> friend in birthdays)
        {
            if (friend.Value.Month == today.Month)
            {
                Console.WriteLine("  " + friend.Key + " - " + friend.Value.ToString("dd.MM.yyyy"));
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("  Таких друзей нет");
    }
}