using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("1. Добавить запись в дневник");
Console.WriteLine("2. Собрать файлы из папки и подпапок");
Console.Write("Задание: ");

try
{
    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            AddDiaryEntry();
            break;

        case "2":
            string source = ReadDirectory("Исходная папка: ");
            string destination = ReadDirectory("Папка назначения: ");
            Console.WriteLine($"Перемещено файлов: {MoveFiles(source, destination)}");
            break;

        default:
            Console.WriteLine("Выберите 1 или 2.");
            break;
    }
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}

static void AddDiaryEntry()
{
    Console.Write("Текст записи: ");
    string? entry = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(entry))
    {
        Console.WriteLine("Запись пуста.");
        return;
    }

    string diary = Path.GetFullPath("diary.txt");
    File.AppendAllText(diary, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {entry}{Environment.NewLine}");
    Console.WriteLine($"Запись добавлена в {diary}");
}

static string ReadDirectory(string prompt)
{
    Console.Write(prompt);
    string? path = Console.ReadLine()?.Trim().Trim('"');
    return string.IsNullOrWhiteSpace(path)
        ? throw new ArgumentException("Укажите путь к папке.")
        : Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
}

static int MoveFiles(string source, string destination)
{
    var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    if (string.Equals(source, destination, comparison))
        throw new ArgumentException("Исходная папка и папка назначения должны различаться.");
    if (!Directory.Exists(source))
        throw new DirectoryNotFoundException($"Исходная папка не найдена: {source}");

    Directory.CreateDirectory(destination);
    var pending = new Stack<string>();
    pending.Push(source);
    int moved = 0;
    while (pending.TryPop(out string? directory))
    {
        foreach (string subdirectory in Directory.EnumerateDirectories(directory))
        {
            if (!string.Equals(subdirectory, destination, comparison) &&
                !File.GetAttributes(subdirectory).HasFlag(FileAttributes.ReparsePoint))
                pending.Push(subdirectory);
        }
            
        foreach (string file in Directory.GetFiles(directory))
        {
            string target = GetTargetPath(destination, Path.GetFileName(file));
            File.Move(file, target);
            moved++;
            Console.WriteLine($"{Path.GetRelativePath(source, file)} → {Path.GetFileName(target)}");
        }
    }
    return moved;
}

static string GetTargetPath(string folder, string name)
{
    string target = Path.Combine(folder, name);
    string stem = Path.GetFileNameWithoutExtension(name);
    string extension = Path.GetExtension(name);
    for (int suffix = 1; File.Exists(target) || Directory.Exists(target); suffix++)
        target = Path.Combine(folder, $"{stem} ({suffix}){extension}");
    return target;
}
