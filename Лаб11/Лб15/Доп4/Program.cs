using System;
using System.Reflection;

class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }

    public string Add(string a, string b)
    {
        return a + b;
    }

    public void Reset()
    {
    }
}

class Program
{
    static void PrintOverloads(Type type, string methodName)
    {
        MethodInfo[] methods = type.GetMethods();
        int count = 0;

        foreach (MethodInfo method in methods)
        {
            if (method.Name != methodName)
            {
                continue;
            }

            count++;
            ParameterInfo[] parameters = method.GetParameters();

            Console.WriteLine($"Перегрузка {count}:");
            Console.WriteLine($"  Количество параметров: {parameters.Length}");

            foreach (ParameterInfo param in parameters)
            {
                Console.WriteLine($"  Параметр {param.Position}: {param.ParameterType.Name} {param.Name}");
            }

            Console.WriteLine($"  Возвращаемый тип: {method.ReturnType.Name}");
        }

        if (count == 0)
        {
            Console.WriteLine($"Метод {methodName} в типе {type.Name} не найден");
        }
    }

    static void Main()
    {
        PrintOverloads(typeof(Calculator), "Add");
        Console.WriteLine();
        PrintOverloads(typeof(Calculator), "Reset");
        Console.WriteLine();
        PrintOverloads(typeof(Calculator), "Multiply");
    }
}