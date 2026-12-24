using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string textPath = args.Length > 0 ? Path.ChangeExtension(args[0], ".txt") : GetDefaultPath();
var cities = new List<City>
{
    new("Минск", "Беларусь", 1_992_862),
    new("Гродно", "Беларусь", 361_115),
    new("Вильнюс", "Литва", 607_404)
};

var restored = new List<City>();
using (var buffer = new MemoryStream())
{
    using (var writer = new BinaryWriter(buffer, Encoding.UTF8, leaveOpen: true))
    {
        writer.Write(cities.Count);
        foreach (City city in cities)
            city.WriteTo(writer);
    }

    buffer.Position = 0;
    using var reader = new BinaryReader(buffer, Encoding.UTF8, leaveOpen: true);
    int count = reader.ReadInt32();
    for (int i = 0; i < count; i++)
        restored.Add(City.ReadFrom(reader));
}
if (!cities.SequenceEqual(restored))
    throw new InvalidDataException("Список изменился после сериализации.");

string[] lines = restored.Select(city =>
    $"{city.Name}, {city.Country} — {city.Population:N0} жителей").ToArray();
File.WriteAllLines(textPath, lines, Encoding.UTF8);

Console.WriteLine($"Текстовый файл: {Path.GetFullPath(textPath)}");
foreach (string line in lines)
    Console.WriteLine(line);

static string GetDefaultPath([CallerFilePath] string sourceFile = "")
{
    string projectFolder = Path.GetDirectoryName(sourceFile)!;
    return Path.GetFullPath(Path.Combine(projectFolder, "..", "cities.txt"));
}

[Serializable]
public sealed record class City : ISerializable
{
    public readonly string Name;
    public readonly string Country;
    public readonly int Population;

    public City(string name, string country, int population)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        ArgumentOutOfRangeException.ThrowIfNegative(population);
        (Name, Country, Population) = (name, country, population);
    }

    private City(SerializationInfo info, StreamingContext context)
        : this(
            info.GetString(nameof(Name)) ?? throw new SerializationException("Имя города отсутствует."),
            info.GetString(nameof(Country)) ?? throw new SerializationException("Страна отсутствует."),
            info.GetInt32(nameof(Population)))
    {
    }

    public void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        info.AddValue(nameof(Name), Name);
        info.AddValue(nameof(Country), Country);
        info.AddValue(nameof(Population), Population);
    }

    public void WriteTo(BinaryWriter writer)
    {
        SerializationInfo info = CreateInfo();
        GetObjectData(info, default);
        writer.Write(info.GetString(nameof(Name))!);
        writer.Write(info.GetString(nameof(Country))!);
        writer.Write(info.GetInt32(nameof(Population)));
    }

    public static City ReadFrom(BinaryReader reader)
    {
        SerializationInfo info = CreateInfo();
        info.AddValue(nameof(Name), reader.ReadString());
        info.AddValue(nameof(Country), reader.ReadString());
        info.AddValue(nameof(Population), reader.ReadInt32());
        return new City(info, default);
    }

#pragma warning disable SYSLIB0050
    private static SerializationInfo CreateInfo() => new(typeof(City), new FormatterConverter());
#pragma warning restore SYSLIB0050
}
