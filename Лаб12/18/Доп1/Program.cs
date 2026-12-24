using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string directory = Directory.CreateTempSubdirectory("lab18-serializer-").FullName;
var serializer = new UniversalSerializer<CatalogItem>();
var item = new CatalogItem { Name = "Тетрадь", Quantity = 10, Price = 2.50m };

foreach (string extension in new[] { ".dat", ".xml", ".json" })
{
    string path = Path.Combine(directory, "item" + extension);
    serializer.Save(item, path);
    ShowRestored(path);
}

string explicitFormat = Path.Combine(directory, "item.backup");
serializer.Save(item, explicitFormat, SerializationFormat.Json);
ShowRestored(explicitFormat, SerializationFormat.Json);
try
{
    serializer.Load(explicitFormat);
}
catch (NotSupportedException error)
{
    Console.WriteLine(error.Message);
}
Console.WriteLine($"Файлы: {directory}");

void ShowRestored(string path, SerializationFormat? format = null)
{
    CatalogItem restored = serializer.Load(path, format);
    if (restored != item)
        throw new InvalidDataException("Данные после загрузки отличаются.");
    Console.WriteLine($"{Path.GetFileName(path)}: {restored.Name}, {restored.Quantity} шт., {restored.Price:F2} BYN");
}
