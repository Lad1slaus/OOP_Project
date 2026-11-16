using System;

// Класс для выполнения операций над матрицами
class MatrixCalculator
{
    // Сложение двух матриц одинаковой размерности
    public static int[,] Add(int[,] a, int[,] b)
    {
        int rowsA = a.GetLength(0), colsA = a.GetLength(1);
        int rowsB = b.GetLength(0), colsB = b.GetLength(1);

        if (rowsA != rowsB || colsA != colsB)
            throw new ArgumentException(
                "Размерности матриц не совпадают, сложение невозможно.");

        int[,] result = new int[rowsA, colsA];
        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsA; j++)
                result[i, j] = a[i, j] + b[i, j];

        return result;
    }

    // Умножение матрицы на число
    public static int[,] MultiplyByScalar(int[,] a, int scalar)
    {
        int rows = a.GetLength(0), cols = a.GetLength(1);
        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = a[i, j] * scalar;

        return result;
    }

    // Умножение двух матриц (A[m x n] * B[n x k] = C[m x k])
    public static int[,] Multiply(int[,] a, int[,] b)
    {
        int rowsA = a.GetLength(0), colsA = a.GetLength(1);
        int rowsB = b.GetLength(0), colsB = b.GetLength(1);

        if (colsA != rowsB)
            throw new ArgumentException(
                "Число столбцов первой матрицы должно быть равно " +
                "числу строк второй матрицы.");

        int[,] result = new int[rowsA, colsB];
        for (int i = 0; i < rowsA; i++)
        {
            for (int j = 0; j < colsB; j++)
            {
                int sum = 0;
                for (int k = 0; k < colsA; k++)
                    sum += a[i, k] * b[k, j];
                result[i, j] = sum;
            }
        }
        return result;
    }

    // Сумма и произведение всех элементов матрицы (кортеж)
    public static (long sum, long product) SumAndProduct(int[,] matrix)
    {
        long sum = 0;
        long product = 1;
        int rows = matrix.GetLength(0), cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                sum += matrix[i, j];
                product *= matrix[i, j];
            }

        return (sum, product);
    }

    public static void Print(int[,] matrix, string title)
    {
        Console.WriteLine(title);
        int rows = matrix.GetLength(0), cols = matrix.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write($"{matrix[i, j],4}");
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        int[,] a = { { 1, 2, 3 }, { 4, 5, 6 } };
        int[,] b = { { 7, 8, 9 }, { 10, 11, 12 } };
        int[,] c = { { 1, 2 }, { 3, 4 }, { 5, 6 } };

        MatrixCalculator.Print(a, "Матрица A:");
        MatrixCalculator.Print(b, "Матрица B:");
        MatrixCalculator.Print(c, "Матрица C:");

        var sumAB = MatrixCalculator.Add(a, b);
        MatrixCalculator.Print(sumAB, "A + B:");

        var scaled = MatrixCalculator.MultiplyByScalar(a, 3);
        MatrixCalculator.Print(scaled, "A * 3:");

        var mult = MatrixCalculator.Multiply(a, c);   // [2x3] * [3x2] = [2x2]
        MatrixCalculator.Print(mult, "A * C:");

        var (sum, product) = MatrixCalculator.SumAndProduct(a);
        Console.WriteLine($"Сумма элементов A: {sum}, произведение: {product}");
    }
}