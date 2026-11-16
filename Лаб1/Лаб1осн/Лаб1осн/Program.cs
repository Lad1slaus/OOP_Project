using System;

namespace Task10
{
    class Program
    {
        // принимает object, при вызове с int происходит упаковка
        static void TryModifyBoxed(object obj)
        {
            // Распаковка object обратно в int, создаётся локальная копия значения
            int unboxed = (int)obj;
            // Копия +5, осн не меняется
            unboxed += 5;
            // Выводим значение копии внутри метода
            Console.WriteLine($"  Внутри метода: unboxed = {unboxed} - это копия");
        }

        static void CalculateStats(double a, double b, double c, out double average, out double sum)
        {
            sum = a + b + c;
            average = sum / 3;
        }

        static void Main()
        {
            Console.WriteLine("Зд. 1упаковка int в object\n");

            // Исходное значение int
            int count = 10;
 
            Console.WriteLine($"До count = {count}");
            // Передаём int в метод, ожидающий object, происходит упаковка
            TryModifyBoxed(count);
            Console.WriteLine($"После count = {count}");

            Console.WriteLine("Зд 2 сумма и среднее через out\n");
            double n1 = 4, n2 = 9, n3 = 14;
            // Вызываем метод, объявляя переменные average и sum прямо в вызове
            CalculateStats(n1, n2, n3, out double average, out double sum);
            Console.WriteLine($"Числа: {n1}, {n2}, {n3}");
            // Печатаем результаты, полученные через out параметры
            Console.WriteLine($"Сумма = {sum}, Среднее = {average}");
        }
    }
}