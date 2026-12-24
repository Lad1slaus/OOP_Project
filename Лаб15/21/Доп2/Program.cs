using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var processor = new PriorityProcessor();
processor.Enqueue("Очистка временных данных", Priority.Low, () => Task.Delay(160));
processor.Enqueue("Обновление отчёта", Priority.Medium, () => Task.Delay(220));
processor.Enqueue("Проверка подключения", Priority.High, () => Task.Delay(180));
processor.Enqueue("Проверка состояния сервиса", Priority.High, () => Task.Delay(130));
processor.Enqueue("Формирование сводки", Priority.Medium, () => Task.Delay(120));

await processor.ProcessAsync();

enum Priority
{
    High,
    Medium,
    Low
}

sealed class PriorityProcessor
{
    private readonly PriorityQueue<Job, (Priority Level, int Order)> _jobs = new();
    private int _order;

    public void Enqueue(string name, Priority priority, Func<Task> action)
    {
        _jobs.Enqueue(new Job(name, action), (priority, _order++));
        Console.WriteLine($"В очереди ({Describe(priority)}): {name}");
    }

    public async Task ProcessAsync()
    {
        while (_jobs.TryDequeue(out Job? job, out var priority))
        {
            Console.WriteLine($"Начало ({Describe(priority.Level)}): {job.Name}");
            try
            {
                await job.Action();
                Console.WriteLine($"Завершено: {job.Name}");
            }
            catch (Exception error)
            {
                Console.WriteLine($"Завершено с ошибкой: {job.Name}. {error.Message}");
            }
        }
    }

    private static string Describe(Priority priority) => priority switch
    {
        Priority.High => "высокий",
        Priority.Medium => "средний",
        Priority.Low => "низкий",
        _ => throw new ArgumentOutOfRangeException(nameof(priority))
    };

    private sealed record Job(string Name, Func<Task> Action);
}
