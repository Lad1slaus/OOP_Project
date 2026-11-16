using System;

namespace Advanced2_ValueVsRefParams
{
    class Program
    {
        static void AssignNewValues(int byValue, ref int byRef)
        {
            byValue = 999;
            byRef = 999;
        }

        static void Main()
        {
            Console.WriteLine("Один параметр по значению, другой по ссылке\n");

            int a = 1, b = 2;
            Console.WriteLine($"Д a = {a}, b = {b}");
            AssignNewValues(a, ref b);
            Console.WriteLine($"После a = {a}, b = {b}");

            Console.WriteLine("Теперь поменяем переменные местами:\n");
            int c = 3, d = 4;
            Console.WriteLine($"До c = {c}, d = {d}");
            AssignNewValues(d, ref c); // роли поменялись
            Console.WriteLine($"После c = {c}, d = {d}");
        }
    }
}