using System;
using System.Collections.Generic;

interface IUniqueStorage<T>
{
    void AddUnique(T item);

    void Remove(T item);

    T Find(T item);

    T[] GetAllUnique();
}

class UniqueStorage<T> : IUniqueStorage<T> where T : IEquatable<T>
{
    private T[] items = new T[0];

    private int IndexOf(T item)
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].Equals(item))
            {
                return i;
            }
        }
        return -1;
    }

    public void AddUnique(T item)
    {
        try
        {
        
            if (IndexOf(item) != -1)
            {
                throw new InvalidOperationException($"Элемент {item} уже есть в хранилище");
            }

           
            Array.Resize(ref items, items.Length + 1);
            items[items.Length - 1] = item;
            Console.WriteLine($"Добавлен элемент {item}");
        }
        finally
        {
            Console.WriteLine($"Лог AddUnique({item}) завершен, всего элементов {items.Length}");
        }
    }

    public void Remove(T item)
    {
        try
        {
            int index = IndexOf(item);
            if (index == -1)
            {
                throw new KeyNotFoundException($"Элемент {item} не найден");
            }

            for (int i = index; i < items.Length - 1; i++)
            {
                items[i] = items[i + 1];
            }
            Array.Resize(ref items, items.Length - 1);
            Console.WriteLine($"Удален элемент {item}");
        }
        finally
        {
            Console.WriteLine($"Лог Remove({item}) завершен, всего элементов {items.Length}");
        }
    }

    public T Find(T item)
    {
        try
        {
            int index = IndexOf(item);
            if (index == -1)
            {
                throw new KeyNotFoundException($"Элемент {item} не найден");
            }

            return items[index];
        }
        finally
        {
            Console.WriteLine($"Лог Find({item}) завершен");
        }
    }

    public T[] GetAllUnique()
    {
        try
        {
            //Возвращаем копию чтобы нельзя было изменить хранилище снаружи
            T[] copy = new T[items.Length];
            Array.Copy(items, copy, items.Length);
            return copy;
        }
        finally
        {
            Console.WriteLine("Лог GetAllUnique завершен");
        }
    }
}

class Program
{
    static void TestStorage<T>(string title, T first, T second, T missing) where T : IEquatable<T>
    {
        Console.WriteLine($"Проверка типа {title} ");

        IUniqueStorage<T> storage = new UniqueStorage<T>();

        storage.AddUnique(first);
        storage.AddUnique(second);
        try
        {
            storage.AddUnique(first);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine($"Найден элемент {storage.Find(second)}");
        try
        {
            storage.Find(missing);
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        storage.Remove(first);
        try
        {
            storage.Remove(missing);
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.Write("Оставшиеся элементы:");
        foreach (T item in storage.GetAllUnique())
        {
            Console.Write(" " + item);
        }
        Console.WriteLine("\n");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        TestStorage<int>("int", 10, 20, 99);
        TestStorage<char>("char", 'a', 'b', 'z');
        TestStorage<string>("string", "яблоко", "груша", "киви");
    }
}