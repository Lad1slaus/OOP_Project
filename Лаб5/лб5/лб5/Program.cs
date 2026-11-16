using System;

//Собственное исключение для переполненной очереди
class QueueOverflowException : Exception
{
    public QueueOverflowException(string message) : base(message)
    {
    }
}

//Собственное исключение для неверного индекса
class InvalidIndexException : Exception
{
    //Индекс который вызвал ошибку
    public int Index { get; }

    public InvalidIndexException(int index, int length)
        : base($"Индекс {index} вне границ массива длиной {length}")
    {
        Index = index;
    }
}

class FixedQueue
{
    private int[] items;
    private int head; 
    private int count; 

    public FixedQueue(int capacity)
    {
        items = new int[capacity];
        head = 0;
        count = 0;
    }

    public int Count
    {
        get { return count; }
    }

    
    public void Enqueue(int value)//Добавление элемента в конец очереди
    {
        //Если места нет то выбрасываем исключение
        if (count == items.Length)
        {
            throw new QueueOverflowException($"Очередь переполнена, нельзя добавить {value}");
        }

        int tail = (head + count) % items.Length;
        items[tail] = value;
        count++;
    }

   
    public int Dequeue() //Извлечение элемента из начала очереди
    {
        if (count == 0)
        {
            throw new InvalidOperationException("Очередь пуста");
        }

        int value = items[head];
        head = (head + 1) % items.Length;
        count--;
        return value;
    }

    //Вывод содержимого очереди
    public void Print()
    {
        Console.Write("Очередь:");
        for (int i = 0; i < count; i++)
        {
            Console.Write(" " + items[(head + i) % items.Length]);
        }
        Console.WriteLine();
    }
}

class Program
{
 
    static int GetElement(int[] array, int index)   //Метод получения элемента с проверкой индекса
    {
        if (index < 0 || index >= array.Length)
        {
            throw new InvalidIndexException(index, array.Length);
        }

        return array[index];
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Задание 1. Очередь \n");

        FixedQueue queue = new FixedQueue(3);

        try
        {
            //Добавляем элементы пока не будет переполнения
            for (int i = 1; i <= 5; i++)
            {
                queue.Enqueue(i * 10);
                Console.WriteLine($"Добавлен элемент {i * 10}");
            }
        }
        catch (QueueOverflowException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        finally
        {
            //Выполняется всегда
            Console.WriteLine("Добавление завершено");
            queue.Print();
        }

        //Извлекаем все элементы и пробуем взять лишний
        Console.WriteLine();
        try
        {
            while (true)
            {
                Console.WriteLine($"Извлечен элемент {queue.Dequeue()}");
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nЗадание 2. InvalidIndexException \n");

        int[] numbers = { 5, 15, 25, 35 };
        int[] indexes = { 2, 0, 4, -1 };

        foreach (int index in indexes)
        {
            try
            {
                int value = GetElement(numbers, index);
                Console.WriteLine($"numbers[{index}] = {value}");
            }
            catch (InvalidIndexException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}