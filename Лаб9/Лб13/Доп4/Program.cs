using System;
using System.Collections.Generic;
using System.Text;

class PhoneBook
{
    private readonly Dictionary<string, List<string>> contacts =
        new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, string> owners = new Dictionary<string, string>();

    public bool AddContact(string surname, string phone)
    {
        if (owners.ContainsKey(phone))
        {
            return false;
        }

        if (contacts.TryGetValue(surname, out List<string> existingPhones))
        {
            existingPhones.Add(phone);
            owners[phone] = surname;
            return true;
        }

        contacts[surname] = new List<string> { phone };
        owners[phone] = surname;
        return true;
    }

    public bool AddPhone(string surname, string phone)
    {
        if (!contacts.TryGetValue(surname, out List<string> phones) || owners.ContainsKey(phone))
        {
            return false;
        }

        phones.Add(phone);
        owners[phone] = surname;
        return true;
    }

    public bool RemoveContact(string surname)
    {
        if (!contacts.TryGetValue(surname, out List<string> phones))
        {
            return false;
        }

        foreach (string phone in phones)
        {
            owners.Remove(phone);
        }

        contacts.Remove(surname);
        return true;
    }

    public bool RemovePhone(string surname, string phone)
    {
        if (!contacts.TryGetValue(surname, out List<string> phones) || !phones.Contains(phone))
        {
            return false;
        }

        phones.Remove(phone);
        owners.Remove(phone);
        return true;
    }

    public List<string> FindByName(string surname)
    {
        if (contacts.TryGetValue(surname, out List<string> phones))
        {
            return new List<string>(phones);
        }

        return null;
    }

    public string FindByPhone(string phone)
    {
        if (owners.TryGetValue(phone, out string surname))
        {
            return surname;
        }

        return null;
    }

    public void PrintAll()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("Телефонная книга пуста.");
            return;
        }

        foreach (KeyValuePair<string, List<string>> contact in contacts)
        {
            string phonesText = contact.Value.Count == 0
                ? "нет телефонов"
                : string.Join(", ", contact.Value);

            Console.WriteLine($"{contact.Key}: {phonesText}");
        }
    }
}

class Program
{
    static string Ask(string prompt)
    {
        Console.Write(prompt);
        string value = Console.ReadLine();
        return value == null ? "" : value.Trim();
    }

    static void PrintResult(bool success, string ok, string fail)
    {
        Console.WriteLine(success ? ok : fail);
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        PhoneBook book = new PhoneBook();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Добавить контакт");
            Console.WriteLine("2. Добавить телефон к контакту");
            Console.WriteLine("3. Удалить контакт");
            Console.WriteLine("4. Удалить телефон у контакта");
            Console.WriteLine("5. Найти телефоны по фамилии");
            Console.WriteLine("6. Найти фамилию по телефону");
            Console.WriteLine("7. Показать все контакты");
            Console.WriteLine("0. Выход");

            string choice = Ask("Выбор: ");
            string surname;
            string phone;

            switch (choice)
            {
                case "1":
                    surname = Ask("Фамилия: ");
                    phone = Ask("Телефон: ");
                    if (surname == "" || phone == "")
                    {
                        Console.WriteLine("Поля не могут быть пустыми.");
                        break;
                    }
                    PrintResult(book.AddContact(surname, phone),
                        "Контакт добавлен.",
                        "Не удалось добавить: телефон уже занят.");
                    break;

                case "2":
                    surname = Ask("Фамилия: ");
                    phone = Ask("Новый телефон: ");
                    if (surname == "" || phone == "")
                    {
                        Console.WriteLine("Поля не могут быть пустыми.");
                        break;
                    }
                    PrintResult(book.AddPhone(surname, phone),
                        "Телефон добавлен.",
                        "Не удалось добавить: контакт не найден или телефон уже занят.");
                    break;

                case "3":
                    surname = Ask("Фамилия: ");
                    PrintResult(book.RemoveContact(surname),
                        "Контакт удален.",
                        "Контакт не найден.");
                    break;

                case "4":
                    surname = Ask("Фамилия: ");
                    phone = Ask("Телефон: ");
                    PrintResult(book.RemovePhone(surname, phone),
                        "Телефон удален.",
                        "Контакт или телефон не найдены.");
                    break;

                case "5":
                    surname = Ask("Фамилия: ");
                    List<string> phones = book.FindByName(surname);
                    if (phones == null)
                    {
                        Console.WriteLine("Контакт не найден.");
                    }
                    else if (phones.Count == 0)
                    {
                        Console.WriteLine("У контакта нет телефонов.");
                    }
                    else
                    {
                        Console.WriteLine($"Телефоны: {string.Join(", ", phones)}");
                    }
                    break;

                case "6":
                    phone = Ask("Телефон: ");
                    string owner = book.FindByPhone(phone);
                    if (owner == null)
                    {
                        Console.WriteLine("Владелец не найден.");
                    }
                    else
                    {
                        Console.WriteLine($"Владелец: {owner}");
                    }
                    break;

                case "7":
                    book.PrintAll();
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню.");
                    break;
            }
        }
    }
}