using System;

class Program
{

    static (double[] columnAverages, double minAverage, int minColumnIndex) AnalyzeColumns(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        double[] columnAverages = new double[cols];

        for (int j = 0; j < cols; j++)
        {
            int sum = 0;

            for (int i = 0; i < rows; i++)
            {
                sum += matrix[i, j];
            }
            columnAverages[j] = (double)sum / rows;
        }

        //  минимум это первый столбец
        double minAverage = columnAverages[0];
        int minColumnIndex = 0;
        for (int j = 1; j < cols; j++)
        {
            if (columnAverages[j] < minAverage)
            {
                // Обновляем минимальное среднее
                minAverage = columnAverages[j];
                // Запоминаем индекс столбца
                minColumnIndex = j;
            }
        }

        // Возвращаем кортеж из трёх значений
        return (columnAverages, minAverage, minColumnIndex);
    }

    static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                // Выводим элемент с выравниванием по правому краю в поле шириной 5
                Console.Write($"{matrix[i, j],5}");
            }
            Console.WriteLine();
        }
    }

    static void Main()
    {

        Random rnd = new Random();

    
        const int rows = 4;
        const int cols = 5;
        int[,] matrix = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {

                matrix[i, j] = rnd.Next(-10, 21);
            }
        }


        Console.WriteLine("Задание 1");
        Console.WriteLine("Исходная матрица:");
        PrintMatrix(matrix);

        // Находим номер строки с наибольшим количеством отрицательных элементов
        // Индекс -1 означает что пока не найдена

        int rowWithMaxNegatives = -1;

        // Максимальное количество отрицательных элементов, -1 чтобы любая строка обновила значение
        int maxNegativeCount = -1;

        for (int i = 0; i < rows; i++)
        {
            int negativeCount = 0;
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] < 0)
                {
                    negativeCount++;
                }
            }

            // Если в текущей строке отрицательных больше чем в найденной ранее
            if (negativeCount > maxNegativeCount)
            {
                // Обновляем максимум
                maxNegativeCount = negativeCount;
                // Запоминаем индекс строки
                rowWithMaxNegatives = i;
            }
        }

        Console.WriteLine($"\nСтрока с наибольшим количеством отрицательных элементов: {rowWithMaxNegatives} " +
                           $"индекс с 0, количество отрицательных элементов: {maxNegativeCount}");

        Console.WriteLine("\nЗадание 2");
        Console.WriteLine("Матрица для анализа:");
        PrintMatrix(matrix);

        // Вызываем метод анализа столбцов, получаем кортеж с результатами
        var result = AnalyzeColumns(matrix);

        Console.WriteLine("\nСредние значения по столбцам:");
        for (int j = 0; j < result.columnAverages.Length; j++)
        {
            Console.WriteLine($"Столбец {j}: {result.columnAverages[j]:F2}");
        }

        Console.WriteLine($"\nМинимальное среднее значение: {result.minAverage:F2}");
        Console.WriteLine($"Индекс столбца с минимальным средним: {result.minColumnIndex}");
    }
}