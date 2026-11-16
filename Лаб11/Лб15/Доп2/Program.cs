using System;
using System.Reflection;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static bool CompareObjects(object a, object b)
    {
        if (a == null || b == null)
        {
            return a == b;
        }

        Type typeA = a.GetType();
        Type typeB = b.GetType();

        if (typeA != typeB)
        {
            return false;
        }

        PropertyInfo[] properties = typeA.GetProperties();

        foreach (PropertyInfo prop in properties)
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
            {
                continue;
            }

            object valueA = prop.GetValue(a);
            object valueB = prop.GetValue(b);

            if (!Equals(valueA, valueB))
            {
                return false;
            }
        }

        return true;
    }

    static void Main()
    {
        Person p1 = new Person { Name = "Иван", Age = 20, City = "Минск" };
        Person p2 = new Person { Name = "Иван", Age = 20, City = "Минск" };
        Person p3 = new Person { Name = "Пётр", Age = 20, City = "Минск" };

        Console.WriteLine($"p1 и p2: {CompareObjects(p1, p2)}");
        Console.WriteLine($"p1 и p3: {CompareObjects(p1, p3)}");
        Console.WriteLine($"p1 и null: {CompareObjects(p1, null)}");
        Console.WriteLine($"p1 и строка: {CompareObjects(p1, "text")}");
    }
}