using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

interface IStorage
{
    void Save(string data);

    string Load();
}
interface IConfigurable
{
    Dictionary<string, string> Config { get; set; }
}

class FileStorage : IStorage, IConfigurable
{
    public Dictionary<string, string> Config { get; set; }

    public FileStorage(string path, bool append)
    {
        //задаем настройки по умолчанию
        Config = new Dictionary<string, string>
        {
            ["Path"] = path,
            ["Append"] = append.ToString()
        };
    }

    public void Save(string data)
    {
        string path = Config["Path"];

        if (bool.Parse(Config["Append"]))
            File.AppendAllText(path, data + Environment.NewLine, Encoding.UTF8);
        else
            File.WriteAllText(path, data, Encoding.UTF8);

        Console.WriteLine($"Данные записаны в файл: {path}");
    }

    public string Load()
    {
        string path = Config["Path"];

        if (!File.Exists(path))
            return string.Empty;

        return File.ReadAllText(path, Encoding.UTF8);
    }
}

class DatabaseStorage : IStorage, IConfigurable
{
    public Dictionary<string, string> Config { get; set; }

    private readonly List<string> _records = new List<string>();

    public DatabaseStorage(string server, string database, int maxRecords)
    {
        Config = new Dictionary<string, string>
        {
            ["Server"] = server,
            ["Database"] = database,
            ["MaxRecords"] = maxRecords.ToString()
        };
    }

    public void Save(string data)
    {
        int max = int.Parse(Config["MaxRecords"]);

        //проверяем лимит записей из настроек
        if (_records.Count >= max)
        {
            Console.WriteLine("Таблица заполнена, запись не добавлена");
            return;
        }

        _records.Add(data);
        Console.WriteLine($"Запись добавлена в базу {Config["Database"]} на сервере {Config["Server"]}");
    }

    public string Load()
    {
        //склеиваем все записи в одну строку
        return string.Join(Environment.NewLine, _records);
    }
}

class Program
{
    static void Main()
    {
        //включаем вывод русских букв в консоли
        Console.OutputEncoding = Encoding.UTF8;

        string tempFile = Path.Combine(Path.GetTempPath(), "lab7_storage.txt");

        Console.WriteLine(" Задание 1: интерфейс IStorage \n");

        IStorage[] storages =
        {
            new FileStorage(tempFile, false),
            new DatabaseStorage("localhost", "LabDb", 2)
        };

        foreach (IStorage storage in storages)
        {
            storage.Save(" хранилище");
            Console.WriteLine($"Загружено: {storage.Load()}\n");
        }

        Console.WriteLine("Задание 2: интерфейс IConfigurable\n");

        foreach (IStorage storage in storages)
        {
            //проверяем, поддерживает ли объект настройки
            if (storage is IConfigurable configurable)
            {
                Console.WriteLine($"Настройки {storage.GetType().Name}:");
                foreach (KeyValuePair<string, string> pair in configurable.Config)
                    Console.WriteLine($"   {pair.Key} = {pair.Value}");
            }
        }

        IConfigurable dbConfig = storages[1] as IConfigurable;
        dbConfig.Config["MaxRecords"] = "1";
        Console.WriteLine("\nЛимит записей базы уменьшен до 1:");
        storages[1].Save("Вторая запись");

        //удаляем временный файл
        if (File.Exists(tempFile))
            File.Delete(tempFile);
    }
}