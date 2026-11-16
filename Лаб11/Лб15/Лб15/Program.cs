using System;
using System.Reflection;

interface IAuthorizable
{
    bool CheckPassword(string pass);
}

interface IPrintable
{
    void Print();
}

class User : IAuthorizable, IPrintable
{
    private string login;
    private string password;
    private string email;

    public string Login
    {
        get { return login; }
        set { login = value; }
    }

    public string Password
    {
        get { return password; }
        set { password = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public User()
    {
        login = "guest";
        password = "";
        email = "";
    }

    public User(string login, string password, string email)
    {
        this.login = login;
        this.password = password;
        this.email = email;
    }

    public bool CheckPassword(string pass)
    {
        return password == pass;
    }

    public void Print()
    {
        Console.WriteLine($"{login} {email}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1. Поля класса User");
        Type userType = typeof(User);
        FieldInfo[] fields = userType.GetFields(
            BindingFlags.Instance | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic);

        foreach (FieldInfo field in fields)
        {
            string access = field.IsPublic ? "public" : "private";
            Console.WriteLine($"{access} {field.FieldType.Name} {field.Name}");
        }

        Console.WriteLine();
        Console.WriteLine("Задание 2. Интерфейсы текущей сборки");
        Assembly assembly = Assembly.GetExecutingAssembly();
        Type[] types = assembly.GetTypes();

        foreach (Type type in types)
        {
            if (type.IsInterface)
            {
                Console.WriteLine(type.FullName);
            }
        }
    }
}