using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[] numbers = { 4, 7, 3, 3, 12, 5, 8, 20, 15, 16, 9, 10, 4, 6 };

        Console.WriteLine("Задание 1");
        Console.WriteLine("Исходный массив: " + string.Join(", ", numbers));

        int[] indices = new int[numbers.Length - 1];
        for (int i = 0; i < indices.Length; i++)
            indices[i] = i + 1;

        int[] greaterIndices = Array.FindAll(indices, i => numbers[i] > numbers[i - 1]);

        int[] greaterValues = Array.ConvertAll(greaterIndices, i => numbers[i]);
        Console.WriteLine("Числа больше предыдущего элемента: " + string.Join(", ", greaterValues));

        int[] differences = Array.ConvertAll(greaterIndices, i => numbers[i] - numbers[i - 1]);
        Console.WriteLine("Разности с предыдущим элементом: " + string.Join(", ", differences));

        Console.WriteLine();
        Console.WriteLine("Задание 2");

        Predicate<int> isFibonacci = n =>
        {
            if (n < 0)
                return false;

            Predicate<long> isSquare = v =>
            {
                long r = (long)Math.Sqrt(v);
                while (r * r > v)
                    r--;
                while ((r + 1) * (r + 1) <= v)
                    r++;
                return r * r == v;
            };

            long sq = (long)n * n * 5;
            return isSquare(sq + 4) || (sq >= 4 && isSquare(sq - 4));
        };

        int[] test = { 10, 14, 22, 21, 34, 55, 100 };
        Console.WriteLine("Массив: " + string.Join(", ", test));

        if (Array.Exists(test, isFibonacci))
        {
            int firstFibonacci = Array.Find(test, isFibonacci);
            Console.WriteLine("Первое число Фибоначчи: " + firstFibonacci);
        }
        else
        {
            Console.WriteLine("Чисел Фибоначчи в массиве нет");
        }

        Console.WriteLine("Массив из задания 1: " + string.Join(", ", numbers));
        if (Array.Exists(numbers, isFibonacci))
        {
            int firstFibonacci = Array.Find(numbers, isFibonacci);
            Console.WriteLine("Первое число Фибоначчи: " + firstFibonacci);
        }
        else
        {
            Console.WriteLine("Чисел Фибоначчи в массиве нет");
        }
    }
}