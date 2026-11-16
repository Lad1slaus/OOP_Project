using System;
using System.Globalization;

class Program
{
    static string Format(double[] array)
    {
        if (array.Length == 0)
            return "(пусто)";

        return string.Join(", ", Array.ConvertAll(array, x => x.ToString("F2", CultureInfo.InvariantCulture)));
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();

            if (line != null)
            {
                line = line.Trim().Replace(',', '.');

                double value;
                if (double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                    return value;
            }

            Console.WriteLine("Некорректное число, повторите ввод");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        double[] numbers = { 3.5, 7.2, 1.8, 9.4, 5.0, 2.6, 8.1, 4.3, 6.7, 0.9 };

        Console.WriteLine("Задание 1");
        Console.WriteLine("Исходный массив: " + Format(numbers));

        double sum = 0;
        foreach (double number in numbers)
            sum += number;
        double average = sum / numbers.Length;
        Console.WriteLine("Среднее арифметическое: " + average.ToString("F2", CultureInfo.InvariantCulture));

        double[] belowAverage = Array.FindAll(numbers, x => x < average);
        Console.WriteLine("Числа меньше среднего: " + Format(belowAverage));

        double[] multiplied = Array.ConvertAll(belowAverage, x => x * 1.5);
        Console.WriteLine("Результат после умножения на 1.5: " + Format(multiplied));

        Console.WriteLine();
        Console.WriteLine("Задание 2");
        Console.WriteLine("Массив: " + Format(numbers));

        double a = ReadDouble("Введите A: ");
        double b = ReadDouble("Введите B: ");

        if (a > b)
        {
            double temp = a;
            a = b;
            b = temp;
        }

        Predicate<double> inInterval = x => x >= a && x <= b;

        double[] inRange = Array.FindAll(numbers, inInterval);
        Console.WriteLine("Числа из интервала [" + a.ToString(CultureInfo.InvariantCulture) + ", " + b.ToString(CultureInfo.InvariantCulture) + "]: " + Format(inRange));
        Console.WriteLine("Количество: " + inRange.Length);
    }
}