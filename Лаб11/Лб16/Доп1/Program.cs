using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Property)]
class TrackChangesAttribute : Attribute
{
}

class Employee
{
    [TrackChanges]
    public string Name { get; set; }

    [TrackChanges]
    public string Position { get; set; }

    [TrackChanges]
    public decimal Salary { get; set; }

    public int Id { get; set; }
}

class ChangeTracker
{
    private object target;
    private PropertyInfo[] props;
    private object[] oldValues;

    public ChangeTracker(object obj)
    {
        target = obj;

        PropertyInfo[] all = obj.GetType().GetProperties();
        int count = 0;

        foreach (PropertyInfo prop in all)
        {
            if (Attribute.IsDefined(prop, typeof(TrackChangesAttribute)))
            {
                count++;
            }
        }

        props = new PropertyInfo[count];
        oldValues = new object[count];

        int index = 0;
        foreach (PropertyInfo prop in all)
        {
            if (Attribute.IsDefined(prop, typeof(TrackChangesAttribute)))
            {
                props[index] = prop;
                oldValues[index] = prop.GetValue(obj);
                index++;
            }
        }
    }

    public string[] GetChanges()
    {
        string[] changes = new string[props.Length];
        int count = 0;

        for (int i = 0; i < props.Length; i++)
        {
            object current = props[i].GetValue(target);

            if (!Equals(current, oldValues[i]))
            {
                changes[count] = $"{props[i].Name}: было '{oldValues[i]}', стало '{current}'";
                count++;
            }
        }

        Array.Resize(ref changes, count);
        return changes;
    }

    public void AcceptChanges()
    {
        for (int i = 0; i < props.Length; i++)
        {
            oldValues[i] = props[i].GetValue(target);
        }
    }
}

class Program
{
    static void PrintChanges(ChangeTracker tracker)
    {
        string[] changes = tracker.GetChanges();

        if (changes.Length == 0)
        {
            Console.WriteLine("Изменений нет");
            return;
        }

        foreach (string change in changes)
        {
            Console.WriteLine(change);
        }
    }

    static void Main()
    {
        Employee employee = new Employee { Id = 1, Name = "Иван", Position = "Стажёр", Salary = 500 };
        ChangeTracker tracker = new ChangeTracker(employee);

        Console.WriteLine("Сразу после создания трекера:");
        PrintChanges(tracker);

        employee.Position = "Разработчик";
        employee.Salary = 1500;
        employee.Id = 2;

        Console.WriteLine();
        Console.WriteLine("После изменения должности, оклада и Id (Id не отслеживается):");
        PrintChanges(tracker);

        tracker.AcceptChanges();

        Console.WriteLine();
        Console.WriteLine("После AcceptChanges:");
        PrintChanges(tracker);

        employee.Name = "Пётр";

        Console.WriteLine();
        Console.WriteLine("После изменения имени:");
        PrintChanges(tracker);
    }
}