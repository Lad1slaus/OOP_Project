using System.Runtime.Serialization;
using System.Text.Json;
using System.Xml.Serialization;

public enum SerializationFormat
{
    Binary,
    Xml,
    Json
}

public sealed class UniversalSerializer<T> where T : notnull
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public void Save(T obj, string fileName, SerializationFormat? format = null)
    {
        ArgumentNullException.ThrowIfNull(obj);
        SerializationFormat selected = format ?? DetectFormat(fileName);
        string target = Path.GetFullPath(fileName);
        // Сначала сохраняем данные рядом с целевым файлом, затем заменяем его целиком.
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                Write(stream, obj, selected);

            File.Move(temporary, target, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static void Write(Stream stream, T obj, SerializationFormat format)
    {
        switch (format)
        {
            case SerializationFormat.Binary:
                BinarySerialization.Write(stream, obj);
                break;
            case SerializationFormat.Xml:
                new XmlSerializer(typeof(T)).Serialize(stream, obj);
                break;
            case SerializationFormat.Json:
                JsonSerializer.Serialize(stream, obj, JsonOptions);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(format));
        }
    }

    public T Load(string fileName, SerializationFormat? format = null)
    {
        SerializationFormat selected = format ?? DetectFormat(fileName);
        using var stream = File.OpenRead(fileName);
        object? value = selected switch
        {
            SerializationFormat.Binary => BinarySerialization.Read<T>(stream),
            SerializationFormat.Xml => new XmlSerializer(typeof(T)).Deserialize(stream),
            SerializationFormat.Json => JsonSerializer.Deserialize<T>(stream),
            _ => throw new ArgumentOutOfRangeException(nameof(format))
        };
        return value is T result ? result : throw new SerializationException("Файл не содержит объект.");
    }

    public static SerializationFormat DetectFormat(string fileName)
    {
        string extension = Path.GetExtension(fileName);
        return extension.ToLowerInvariant() switch
        {
            ".dat" => SerializationFormat.Binary,
            ".xml" => SerializationFormat.Xml,
            ".json" => SerializationFormat.Json,
            _ => throw new NotSupportedException($"Неизвестное расширение «{extension}». Используйте .dat, .xml или .json.")
        };
    }
}

public sealed record CatalogItem
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
