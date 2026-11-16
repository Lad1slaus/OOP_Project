using System;

class Publication
{
    public string Title { get; set; }
    public int Year { get; set; }

    public Publication(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public void GetInfo()
    {
        Console.WriteLine($"«{Title}», {Year} год");
    }

    public virtual string GetCitationFormat()
    {
        return $"{Title}, {Year}";
    }
}

class Book : Publication
{
    public string Author { get; set; }

    public Book(string title, int year, string author)
        : base(title, year)
    {
        Author = author;
    }

    public override string GetCitationFormat()
    {
        return $"{Author}, {Title}, {Year}";
    }
}

class Article : Publication
{
    public string Journal { get; set; }
    public string Author { get; set; }

    public Article(string title, int year, string author, string journal)
        : base(title, year)
    {
        Author = author;
        Journal = journal;
    }

    public override string GetCitationFormat()
    {
        return $"{Author}, {Title}, {Journal}, {Year}";
    }
}

class Program
{
    static void Main()
    {
        Publication[] publications = new Publication[]
        {
            new Book("Война и мир", 1869, "Лев Толстой"),
            new Article("Чистый код", 2008, "Роберт Мартин", "Тим Оттингер")
        };

        Console.WriteLine("Информация о публикациях\n");
        foreach (var pub in publications)
        {
            pub.GetInfo();
            Console.WriteLine($"Цитирование: {pub.GetCitationFormat()}");
            Console.WriteLine();
        }
    }
}