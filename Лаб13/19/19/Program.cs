using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Задание 1. Передача данных через буфер");
DemonstrateBuffer();

Console.WriteLine("\nЗадание 2. Состояние гонки");
DemonstrateRace();

static void DemonstrateBuffer()
{
    const int count = 5;
    var buffer = new SingleValueBuffer();
    var producer = new Thread(() =>
    {
        for (int i = 1; i <= count; i++)
            buffer.Write(i * 10);
    });
    var consumer = new Thread(() =>
    {
        for (int i = 0; i < count; i++)
            Console.WriteLine($"Потребитель прочитал {buffer.Read()}");
    });
    consumer.Start();
    producer.Start();
    producer.Join();
    consumer.Join();
}

static void DemonstrateRace()
{
    const int iterations = 100_000;
    int counter = 0;
    var first = new Thread(Increment);
    var second = new Thread(Increment);
    first.Start();
    second.Start();
    first.Join();
    second.Join();
    Console.WriteLine($"Ожидаемый счётчик: {2 * iterations}");
    Console.WriteLine($"Счётчик без синхронизации: {counter}");

    void Increment()
    {
        for (int i = 0; i < iterations; i++)
        {
            int oldValue = counter;

            if (i % 1024 == 0)
                Thread.Sleep(1);
            counter = oldValue + 1;
        }
    }
}

sealed class SingleValueBuffer
{
    private int _value;
    private volatile bool _ready;

    public void Write(int value)
    {
        var wait = new SpinWait();
        while (_ready)
            wait.SpinOnce();
        _value = value;
        _ready = true;
    }

    public int Read()
    {
        var wait = new SpinWait();
        while (!_ready)
            wait.SpinOnce();
        int value = _value;
        _ready = false;
        return value;
    }
}
