using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;
try
{
    var converter = new FormatConverter(Path.GetFullPath("conversion-errors.log"));
    if (args.Length == 0)
    {
        string folder = Directory.CreateTempSubdirectory("lab18-converter-").FullName;
        var serializer = new UniversalSerializer<CatalogItem>();
        string dat = Path.Combine(folder, "notebooks.dat");
        string xml = Path.Combine(folder, "pens.xml");
        serializer.Save(new CatalogItem { Name = "Тетрадь", Price = 2.50m, Quantity = 5 }, dat);
        serializer.Save(new CatalogItem { Name = "Ручка", Price = 1.20m, Quantity = 12 }, xml);
        converter.Convert(dat, Path.Combine(folder, "notebooks.xml"));
        converter.ConvertAll([dat, xml], "json");
        Console.WriteLine($"Файлы примера: {folder}");
        Console.WriteLine("Из командной строки: convert <вход> <выход> или batch <dat|xml|json> <файл1> <файл2> ...");
    }
    else if (args is ["convert", var input, var output])
    {
        converter.Convert(input, output);
    }
    else if (args.Length >= 3 && args[0] == "batch")
    {
        if (converter.ConvertAll(args[2..], args[1]) != args.Length - 2)
            Environment.ExitCode = 1;
    }
    else
    {
        throw new ArgumentException("Используйте convert <вход> <выход> или batch <dat|xml|json> <файлы>.");
    }
}
catch (Exception error) when (FormatConverter.IsConversionError(error))
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

public sealed class FormatConverter(string logPath)
{
    private readonly UniversalSerializer<CatalogItem> _serializer = new();

    public void Convert(string inputFile, string outputFile) => ConvertFile(inputFile, outputFile);

    public int ConvertAll(string[] inputFiles, string outputFormat)
    {
        string extension = "." + outputFormat.Trim().TrimStart('.').ToLowerInvariant();
        UniversalSerializer<CatalogItem>.DetectFormat("output" + extension);
        int completed = 0;
        for (int i = 0; i < inputFiles.Length; i++)
        {
            string input = inputFiles[i];
            if (ConvertFile(input, output: null, batchExtension: extension))
                completed++;

            int filled = (int)(20L * (i + 1) / inputFiles.Length);
            Console.WriteLine($"[{new string('#', filled)}{new string('-', 20 - filled)}] {i + 1}/{inputFiles.Length}");
        }
        Console.WriteLine($"Успешно: {completed}/{inputFiles.Length}");
        return completed;
    }

    internal static bool IsConversionError(Exception error) =>
        error is IOException or UnauthorizedAccessException or SerializationException or InvalidOperationException
            or JsonException or NotSupportedException or ArgumentException or System.Xml.XmlException;

    private bool ConvertFile(string input, string? output, string? batchExtension = null)
    {
        try
        {
            if (batchExtension is not null)
                output = FindOutputPath(input, batchExtension);
            ArgumentNullException.ThrowIfNull(output);
            if (string.Equals(Path.GetFullPath(input), Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Пути к исходному файлу и результату должны различаться.");

            CatalogItem item = _serializer.Load(input);
            _serializer.Save(item, output);
            Console.WriteLine($"{input} → {output}");
            return true;
        }
        catch (Exception error) when (IsConversionError(error))
        {
            File.AppendAllLines(logPath, [$"{DateTime.Now:O} | {input} → {output ?? "—"} | {error.Message}"]);
            if (batchExtension is null)
                throw;
            Console.Error.WriteLine($"{input}: {error.Message} (журнал: {logPath})");
            return false;
        }
    }

    private static string FindOutputPath(string input, string extension)
    {
        string fullPath = Path.GetFullPath(input);
        string directory = Path.GetDirectoryName(fullPath)!;
        string stem = Path.GetFileNameWithoutExtension(fullPath);
        string output = Path.Combine(directory, stem + extension);
        int suffix = 1;
        while (File.Exists(output) || Directory.Exists(output) ||
               string.Equals(output, fullPath, StringComparison.OrdinalIgnoreCase))
            output = Path.Combine(directory, $"{stem} ({suffix++}){extension}");
        return output;
    }
}
