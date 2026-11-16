using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace V10
{
    public class Point3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Point3D operator +(Point3D a, Point3D b)
        {
            return new Point3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }


        public static Point3D operator -(Point3D a, Point3D b)
        {
            return new Point3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }


        public static Point3D operator *(Point3D p, double value)
        {
            return new Point3D(p.X * value, p.Y * value, p.Z * value);
        }


        public static bool operator ==(Point3D a, Point3D b)
        {
            if (ReferenceEquals(a, b))
                return true;

            if (a is null || b is null)
                return false;

            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }

        public static bool operator !=(Point3D a, Point3D b)
        {
            return !(a == b);
        }

        public static bool operator true(Point3D p)
        {
            return !(p.X == 0 && p.Y == 0 && p.Z == 0);
        }


        public static bool operator false(Point3D p)
        {
            return p.X == 0 && p.Y == 0 && p.Z == 0;
        }

       
        public static bool operator !(Point3D p)
        {
            return p.X == 0 && p.Y == 0 && p.Z == 0;
        }


        public override bool Equals(object obj)
        {
            if (obj is Point3D other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }

  
    public static class StringExtensions
    {

        public static bool IsValidEmail(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return false;

            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(str, pattern); // возвращает true, если вся строка соответствует шаблону.
        }

        public static List<string> ExtractNumbers(this string str)
        {
            List<string> result = new List<string>();

            if (string.IsNullOrEmpty(str))
                return result;

            MatchCollection matches = Regex.Matches(str, @"-?\d+(\.\d+)?"); //находит все совпадения в строке

            foreach (Match match in matches)
                result.Add(match.Value);

            return result;
        }


        public static string ToCamelCase(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            string[] words = str.Split(new[] { ' ', '_', '-' }, StringSplitOptions.RemoveEmptyEntries); //выкидывает пустые элементы

            if (words.Length == 0)
                return str;

            StringBuilder builder = new StringBuilder();

            builder.Append(words[0].ToLower()); //альтернатива конкатенации

            for (int i = 1; i < words.Length; i++)
            {
                string word = words[i].ToLower();
                builder.Append(char.ToUpper(word[0]));
                builder.Append(word.Substring(1));
            }

            return builder.ToString();
        }
    }

    class Program
    {
        static void Main()
        {
            Point3D p1 = new Point3D(1, 2, 3);
            Point3D p2 = new Point3D(4, 5, 6);
            Point3D origin = new Point3D(0, 0, 0);

            Console.WriteLine($"p1 = {p1}");
            Console.WriteLine($"p2 = {p2}");
            Console.WriteLine($"p1 + p2 = {p1 + p2}");
            Console.WriteLine($"p1 - p2 = {p1 - p2}");
            Console.WriteLine($"p1 * 2 = {p1 * 2}");
            Console.WriteLine($"p1 == p2: {p1 == p2}");
            Console.WriteLine($"p1 != p2: {p1 != p2}");

            if (p1)
                Console.WriteLine("p1 не является началом координат");

            if (!origin)
                Console.WriteLine("origin является началом координат");

            string email = "user.name@example.com";
            string text = "Заказ на 25 книг по цене 120.5 рублей и 3 ручки";
            string phrase = "привет удивительный мир";

            Console.WriteLine();
            Console.WriteLine($"IsValidEmail('{email}'): {email.IsValidEmail()}");
            Console.WriteLine($"ExtractNumbers: {string.Join(", ", text.ExtractNumbers())}");
            Console.WriteLine($"ToCamelCase('{phrase}'): {phrase.ToCamelCase()}");
        }
    }
}