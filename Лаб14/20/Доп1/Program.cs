using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var random = new Random(20);
int[,] smallLeft = Generate(67, random);
int[,] smallRight = Generate(67, random);
var multiplier = new ParallelMatrixMultiplier();
int[,] smallSequential = multiplier.Multiply(smallLeft, smallRight);
int[,] smallParallel = multiplier.MultiplyInParallel(smallLeft, smallRight);
if (!Equal(smallSequential, smallParallel))
    throw new InvalidOperationException("Проверка на матрице 67 × 67 не пройдена.");
Console.WriteLine("Матрица 67 × 67: блочное умножение совпадает с последовательным.");

const int size = 1000;
int[,] left = Generate(size, random);
int[,] right = Generate(size, random);
var timer = Stopwatch.StartNew();
int[,] sequential = multiplier.MultiplySequentially(left, right);
timer.Stop();
double sequentialTime = timer.Elapsed.TotalMilliseconds;
timer.Restart();
int[,] parallel = multiplier.Multiply(left, right);
timer.Stop();
double parallelTime = timer.Elapsed.TotalMilliseconds;
if (!Equal(sequential, parallel))
    throw new InvalidOperationException("Проверка на большой матрице не пройдена.");
Console.WriteLine($"Матрица {size} × {size}: результаты совпадают.");
Console.WriteLine($"Последовательно: {sequentialTime:F2} мс");
Console.WriteLine($"Параллельно блоками: {parallelTime:F2} мс");
Console.WriteLine($"Ускорение: {sequentialTime / parallelTime:F2}×");

static int[,] Generate(int size, Random random)
{
    var matrix = new int[size, size];
    for (int row = 0; row < size; row++)
        for (int column = 0; column < size; column++)
            matrix[row, column] = random.Next(0, 10);
    return matrix;
}

static bool Equal(int[,] first, int[,] second)
{
    for (int row = 0; row < first.GetLength(0); row++)
        for (int column = 0; column < first.GetLength(1); column++)
            if (first[row, column] != second[row, column])
                return false;
    return true;
}

sealed class ParallelMatrixMultiplier
{
    private const int ParallelThreshold = 500;
    private const int BlockSize = 32;

    public int[,] Multiply(int[,] left, int[,] right) =>
        left.GetLength(0) < ParallelThreshold ? MultiplySequentially(left, right) : MultiplyInParallel(left, right);

    public int[,] MultiplySequentially(int[,] left, int[,] right)
    {
        int size = GetSize(left, right);
        var result = new int[size, size];
        MultiplyBlock(left, right, result, rowStart: 0, columnStart: 0, blockSize: size);
        return result;
    }

    public int[,] MultiplyInParallel(int[,] left, int[,] right)
    {
        int size = GetSize(left, right);
        int blocks = (size + BlockSize - 1) / BlockSize;
        var result = new int[size, size];
        Parallel.For(0, blocks * blocks, block =>
        {
            int rowStart = block / blocks * BlockSize;
            int columnStart = block % blocks * BlockSize;

            // Каждая итерация записывает свой блок результата.
            MultiplyBlock(left, right, result, rowStart, columnStart, BlockSize);
        });
        return result;
    }

    private static int GetSize(int[,] left, int[,] right)
    {
        int size = left.GetLength(0);
        if (left.GetLength(1) != size || right.GetLength(0) != size || right.GetLength(1) != size)
            throw new ArgumentException("Матрицы должны быть квадратными и одинакового размера.");
        return size;
    }

    private static void MultiplyBlock(int[,] left, int[,] right, int[,] result,
        int rowStart, int columnStart, int blockSize)
    {
        int size = result.GetLength(0);
        int rowEnd = Math.Min(rowStart + blockSize, size);
        int columnEnd = Math.Min(columnStart + blockSize, size);
        for (int innerStart = 0; innerStart < size; innerStart += blockSize)
        {
            int innerEnd = Math.Min(innerStart + blockSize, size);
            for (int row = rowStart; row < rowEnd; row++)
            {
                for (int k = innerStart; k < innerEnd; k++)
                {
                    int factor = left[row, k];
                    for (int column = columnStart; column < columnEnd; column++)
                        result[row, column] += factor * right[k, column];
                }
            }
        }
    }
}
