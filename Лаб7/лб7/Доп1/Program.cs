using System;
using System.Collections.Generic;
using System.Globalization;

delegate double Operation(double a, double b);

static class MathOperations
{
    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль");
        return a / b;
    }
}

class MemoryCalculator
{
    private double current;
    private readonly Stack<double> undoStack = new Stack<double>();
    private readonly List<string> journal = new List<string>();

    public double Current
    {
        get { return current; }
    }

    public int UndoCount
    {
        get { return undoStack.Count; }
    }

    public static string Format(double value)
    {
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    public void SetValue(double value)
    {
        current = value;
        undoStack.Clear();
        journal.Clear();
        journal.Add("Начало " + Format(value));
    }

    public void Apply(Operation operation, string symbol, double operand)
    {
        double result = operation(current, operand);

        undoStack.Push(current);
        journal.Add(Format(current) + " " + symbol + " " + Format(operand) + " = " + Format(result));
        current = result;
    }

    public bool Undo()
    {
        if (undoStack.Count == 0)
            return false;

        current = undoStack.Pop();
        journal.RemoveAt(journal.Count - 1);
        return true;
    }

    public string[] GetJournal()
    {
        return journal.ToArray();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Калькулятор с памятью на делегатах");
        Console.WriteLine();

        MemoryCalculator calc = new MemoryCalculator();
        calc.SetValue(ReadNumber("Введите начальное число: "));

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Текущее значение: " + MemoryCalculator.Format(calc.Current));
            Console.WriteLine("1 Сложение");
            Console.WriteLine("2 Вычитание");
            Console.WriteLine("3 Умножение");
            Console.WriteLine("4 Деление");
            Console.WriteLine("5 Отменить последнюю операцию");
            Console.WriteLine("6 Показать журнал");
            Console.WriteLine("7 Начать заново с нового числа");
            Console.WriteLine("0 Выход");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();
            if (choice == null)
                break;

            Operation operation = null;
            string symbol = "";

            switch (choice.Trim())
            {
                case "1":
                    operation = MathOperations.Add;
                    symbol = "+";
                    break;
                case "2":
                    operation = MathOperations.Subtract;
                    symbol = "-";
                    break;
                case "3":
                    operation = MathOperations.Multiply;
                    symbol = "*";
                    break;
                case "4":
                    operation = MathOperations.Divide;
                    symbol = "/";
                    break;
                case "5":
                    if (calc.Undo())
                        Console.WriteLine("Последняя операция отменена");
                    else
                        Console.WriteLine("Отменять нечего");
                    break;
                case "6":
                    Console.WriteLine("Журнал операций:");
                    foreach (string line in calc.GetJournal())
                        Console.WriteLine("  " + line);
                    break;
                case "7":
                    calc.SetValue(ReadNumber("Введите новое число: "));
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }

            if (operation != null)
            {
                double operand = ReadNumber("Введите число: ");
                try
                {
                    calc.Apply(operation, symbol, operand);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("Ошибка " + ex.Message);
                }
            }
        }

        Console.WriteLine("Итоговое значение: " + MemoryCalculator.Format(calc.Current));
    }

    static double ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine();
            if (line == null)
                Environment.Exit(0);

            line = line.Trim().Replace(',', '.');
            double value;
            if (double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return value;

            Console.WriteLine("Нужно ввести число");
        }
    }
}