using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Field)]
class DefaultValueAttribute : Attribute
{
    public object Value { get; private set; }

    public DefaultValueAttribute(object value)
    {
        Value = value;
    }
}

[AttributeUsage(AttributeTargets.Property)]
class MaxLengthAttribute : Attribute
{
    public int Length { get; private set; }

    public MaxLengthAttribute(int length)
    {
        Length = length;
    }
}

class Settings
{
    [DefaultValue("Guest")]
    public string userName;

    [DefaultValue(18)]
    public int age;

    [DefaultValue(4.5)]
    private double rating;

    [DefaultValue(true)]
    public bool active;

    public string comment;

    public void Print()
    {
        Console.WriteLine($"userName = {userName}");
        Console.WriteLine($"age = {age}");
        Console.WriteLine($"rating = {rating}");
        Console.WriteLine($"active = {active}");
        Console.WriteLine($"comment = {(comment == null ? "null" : comment)}");
    }
}

class Registration
{
    [MaxLength(10)]
    public string Login { get; set; }

    [MaxLength(20)]
    public string Email { get; set; }

    [MaxLength(6)]
    public string Code { get; set; }

    public string Note { get; set; }
}

class Program
{
    static object CreateWithDefaults(Type type)
    {
        object obj = Activator.CreateInstance(type);

        FieldInfo[] fields = type.GetFields(
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach (FieldInfo field in fields)
        {
            DefaultValueAttribute attr =
                (DefaultValueAttribute)Attribute.GetCustomAttribute(field, typeof(DefaultValueAttribute));

            if (attr != null)
            {
                object value = Convert.ChangeType(attr.Value, field.FieldType);
                field.SetValue(obj, value);
            }
        }

        return obj;
    }

    static bool ValidateMaxLength(object obj)
    {
        bool result = true;
        PropertyInfo[] properties = obj.GetType().GetProperties();

        foreach (PropertyInfo prop in properties)
        {
            MaxLengthAttribute attr =
                (MaxLengthAttribute)Attribute.GetCustomAttribute(prop, typeof(MaxLengthAttribute));

            if (attr == null || prop.PropertyType != typeof(string))
            {
                continue;
            }

            string value = (string)prop.GetValue(obj);

            if (value != null && value.Length > attr.Length)
            {
                Console.WriteLine($"{prop.Name}: длина {value.Length} превышает максимум {attr.Length}");
                result = false;
            }
            else
            {
                Console.WriteLine($"{prop.Name}: длина в пределах нормы (максимум {attr.Length})");
            }
        }

        return result;
    }

    static void Main()
    {
        Console.WriteLine("Зд 1. Значения по умолчанию");
        Settings settings = (Settings)CreateWithDefaults(typeof(Settings));
        settings.Print();

        Console.WriteLine();
        Console.WriteLine("З2. Проверка максимальной длины");

        Registration good = new Registration { Login = "vlad", Email = "vlad@mail.com", Code = "123456", Note = "любая длина заметки" };
        Console.WriteLine("Первый объект:");
        Console.WriteLine($"Результат: {ValidateMaxLength(good)}");

        Registration bad = new Registration { Login = "very_long_login_name", Email = "a@b.by", Code = "1234567" };
        Console.WriteLine("Второй объект:");
        Console.WriteLine($"Результат: {ValidateMaxLength(bad)}");
    }
}