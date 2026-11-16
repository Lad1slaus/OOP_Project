using System;
using System.Globalization;
using System.Reflection;

abstract class FormatAttribute : Attribute
{
    public abstract string Format(object value);
}

[AttributeUsage(AttributeTargets.Property)]
class PhoneFormatAttribute : FormatAttribute
{
    public override string Format(object value)
    {
        string text = value.ToString();
        string digits = "";

        foreach (char c in text)
        {
            if (char.IsDigit(c))
            {
                digits += c;
            }
        }

        if (digits.Length != 12)
        {
            return text;
        }

        return "+" + digits.Substring(0, 3) + " (" + digits.Substring(3, 2) + ") " +
               digits.Substring(5, 3) + "-" + digits.Substring(8, 2) + "-" + digits.Substring(10, 2);
    }
}

[AttributeUsage(AttributeTargets.Property)]
class DateFormatAttribute : FormatAttribute
{
    private string pattern;

    public DateFormatAttribute(string pattern = "dd.MM.yyyy")
    {
        this.pattern = pattern;
    }

    public override string Format(object value)
    {
        if (value is DateTime)
        {
            return ((DateTime)value).ToString(pattern);
        }

        return value.ToString();
    }
}

[AttributeUsage(AttributeTargets.Property)]
class CurrencyFormatAttribute : FormatAttribute
{
    private string currency;

    public CurrencyFormatAttribute(string currency = "BYN")
    {
        this.currency = currency;
    }

    public override string Format(object value)
    {
        double number = Convert.ToDouble(value);
        return number.ToString("N2", CultureInfo.InvariantCulture) + " " + currency;
    }
}

[AttributeUsage(AttributeTargets.Property)]
class UpperCaseAttribute : FormatAttribute
{
    public override string Format(object value)
    {
        return value.ToString().ToUpper();
    }
}

[AttributeUsage(AttributeTargets.Property)]
class LowerCaseAttribute : FormatAttribute
{
    public override string Format(object value)
    {
        return value.ToString().ToLower();
    }
}

class Contact
{
    [UpperCase]
    public string Name { get; set; }

    [LowerCase]
    public string Email { get; set; }

    [PhoneFormat]
    public string Phone { get; set; }

    [DateFormat("dd.MM.yyyy")]
    public DateTime BirthDate { get; set; }

    [CurrencyFormat("BYN")]
    public double Salary { get; set; }

    public string City { get; set; }
}

class ObjectFormatter
{
    public static void Print(object obj)
    {
        PropertyInfo[] properties = obj.GetType().GetProperties();

        foreach (PropertyInfo prop in properties)
        {
            object value = prop.GetValue(obj);
            string text;

            if (value == null)
            {
                text = "null";
            }
            else
            {
                FormatAttribute attr =
                    (FormatAttribute)Attribute.GetCustomAttribute(prop, typeof(FormatAttribute));

                if (attr != null)
                {
                    text = attr.Format(value);
                }
                else
                {
                    text = value.ToString();
                }
            }

            Console.WriteLine($"{prop.Name}: {text}");
        }
    }
}

class Program
{
    static void Main()
    {
        Contact contact = new Contact
        {
            Name = "Иван Петров",
            Email = "Ivan.Petrov@Mail.COM",
            Phone = "375291234567",
            BirthDate = new DateTime(2006, 5, 17),
            Salary = 1234.5,
            City = "Минск"
        };

        ObjectFormatter.Print(contact);
    }
}