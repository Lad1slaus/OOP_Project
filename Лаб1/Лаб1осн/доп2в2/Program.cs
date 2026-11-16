using System;
using System.Collections.Generic;

// Проверка матрицы N x N на то, является ли она магическим квадратом
class MagicSquareChecker
{
    public static (bool isMagic, int magicSum,
                   List<string> mismatches) Check(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        if (matrix.GetLength(1) != n)
            throw new ArgumentException("Матрица должна быть квадратной (N x N).");

        var mismatches = new List<string>();

        // Эталон — сумма элементов первой строки
        int magicSum = 0;
        for (int j = 0; j < n; j++)
            magicSum += matrix[0, j];

        // Проверка сумм по строкам
        for (int i = 0; i < n; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < n; j++)
                rowSum += matrix[i, j];
            if (rowSum != magicSum)
                mismatches.Add($"Строка {i}: сумма = {rowSum}");
        }

        // Проверка сумм по столбцам
        for (int j = 0; j < n; j++)
        {
            int colSum = 0;
            for (int i = 0; i < n; i++)
                colSum += matrix[i, j];
            if (colSum != magicSum)
                mismatches.Add($"Столбец {j}: сумма = {colSum}");
        }

        // Главная диагональ
        int mainDiag = 0;
        for (int i = 0; i < n; i++)
            mainDiag += matrix[i, i];
        if (mainDiag != magicSum)
            mismatches.Add($"Главная диагональ: сумма = {mainDiag}");

        // Побочная диагональ
        int antiDiag = 0;
        for (int i = 0; i < n; i++)
            antiDiag += matrix[i, n - 1 - i];
        if (antiDiag != magicSum)
            mismatches.Add($"Побочная диагональ: сумма = {antiDiag}");

        bool isMagic = mismatches.Count == 0;
        return (isMagic, magicSum, mismatches);
    }

    public static void Print(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{matrix[i, j],4}");
            Console.WriteLine();
        }
    }
}

class Program
{
    static void PrintResult(int[,] m)
    {
        MagicSquareChecker.Print(m);
        var r = MagicSquareChecker.Check(m);
        if (r.isMagic)
        {
            Console.WriteLine($"Это магический квадрат. Магическая сумма = {r.magicSum}");
        }
        else
        {
            Console.WriteLine("Это НЕ магический квадрат. Расхождения:");
            foreach (var line in r.mismatches)
                Console.WriteLine("  " + line);
        }
        Console.WriteLine();
    }

    static void Main()
    {
        // Классический магический квадрат 3x3 (сумма = 15)
        int[,] magic = {
            { 2, 7, 6 },
            { 9, 5, 1 },
            { 4, 3, 8 }
        };

        // Обычная (немагическая) матрица 3x3
        int[,] notMagic = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 10 }
        };

        Console.WriteLine("Матрица 1:");
        PrintResult(magic);

        Console.WriteLine("Матрица 2:");
        PrintResult(notMagic);
    }
}