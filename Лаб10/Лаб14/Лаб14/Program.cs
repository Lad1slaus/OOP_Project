class Program
{
    static void Main()
    {
        int[] numbers = { 5, 12, -34, 7, 98, 12, 45, 100, 23, -12, 56, 78, 9, 41, 67 };

        var twoDigitMethod = numbers
            .Where(n => n >= 10 && n <= 99)
            .OrderBy(n => n);

        Console.WriteLine("Задание 1.1:");
        Console.WriteLine(string.Join(", ", twoDigitMethod));

        var twoDigitQuery = from n in numbers
                            where n >= 10 && n <= 99
                            orderby n
                            select n;

        Console.WriteLine("Задание 1.2:");
        Console.WriteLine(string.Join(", ", twoDigitQuery));

        var groupsMethod = numbers
            .GroupBy(n => n % 5)
            .OrderBy(g => g.Key)
            .Select(g => new { Remainder = g.Key, Count = g.Count(), Sum = g.Sum() });

        Console.WriteLine("\nЗадание 2.1:");
        foreach (var group in groupsMethod)
            Console.WriteLine($"Остаток {group.Remainder}: количество = {group.Count}, сумма = {group.Sum}");


        var groupsQuery = from n in numbers
                          group n by n % 5 into g
                          orderby g.Key
                          select new { Remainder = g.Key, Count = g.Count(), Sum = g.Sum() };

        Console.WriteLine("\nЗадание 2.2");
        foreach (var group in groupsQuery)
            Console.WriteLine($"Остаток {group.Remainder}: количество = {group.Count}, сумма = {group.Sum}");
    }
}
