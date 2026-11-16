using System;
using System.Collections.Generic;

namespace Lb11v10
{
    static class Finder
    {
        public static bool TryFindFirst<T>(List<T> items, Predicate<T> condition, out T result)
        {
            foreach (T item in items)
            {
                if (condition(item))
                {
                    result = item;
                    return true;
                }
            }

            result = default(T);
            return false;
        }
    }

    class MessageEventArgs : EventArgs
    {
        public string Author { get; private set; }
        public string Text { get; private set; }
        public DateTime Time { get; private set; }

        public MessageEventArgs(string author, string text)
        {
            Author = author;
            Text = text;
            Time = DateTime.Now;
        }
    }

    delegate void NewMessageHandler(object sender, MessageEventArgs e);

    class Chat
    {
        public string Name { get; private set; }
        public event NewMessageHandler NewMessage;

        public Chat(string name)
        {
            Name = name;
        }

        public void SendMessage(string author, string text)
        {
            Console.WriteLine();
            Console.WriteLine("[Чат " + Name + "] " + author + " пишет: " + text);

            if (NewMessage != null)
            {
                NewMessage(this, new MessageEventArgs(author, text));
            }
            else
            {
                Console.WriteLine("  Подписчиков нет и сообщение никто не получил");
            }
        }
    }

    class User
    {
        public string Name { get; private set; }
        public int ReceivedCount { get; private set; }

        public User(string name)
        {
            Name = name;
            ReceivedCount = 0;
        }

        public void Join(Chat chat)
        {
            chat.NewMessage += OnNewMessage;
            Console.WriteLine("Пользователь " + Name + " подписался на чат " + chat.Name);
        }

        public void Leave(Chat chat)
        {
            chat.NewMessage -= OnNewMessage;
            Console.WriteLine("Пользователь " + Name + " отписался от чата " + chat.Name);
        }

        private void OnNewMessage(object sender, MessageEventArgs e)
        {
            ReceivedCount++;
            Console.WriteLine("  [" + Name + "] получил от " + e.Author + " в " + e.Time.ToString("T") + ": " + e.Text);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine();

            RunTask1();
            RunTask2();

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода");
            Console.ReadKey();
        }

        static void RunTask1()
        {
            Console.WriteLine("Задание 1 Поиск первого элемента через Predicate");
            Console.WriteLine();

            List<int> numbers = new List<int> { 3, 7, 12, 5, 18, 21, 4, 30 };
            Console.WriteLine("Числа: " + string.Join(", ", numbers));

            Predicate<int> isEven = n => n % 2 == 0;
            Predicate<int> isBig = IsGreaterThan20;

            int foundNumber;
            if (Finder.TryFindFirst(numbers, isEven, out foundNumber))
            {
                Console.WriteLine("Первое четное число: " + foundNumber);
            }
            else
            {
                Console.WriteLine("Четных чисел нет");
            }

            if (Finder.TryFindFirst(numbers, isBig, out foundNumber))
            {
                Console.WriteLine("Первое число больше 20: " + foundNumber);
            }
            else
            {
                Console.WriteLine("Чисел больше 20 нет");
            }

            if (Finder.TryFindFirst(numbers, n => n > 100, out foundNumber))
            {
                Console.WriteLine("Первое число больше 100: " + foundNumber);
            }
            else
            {
                Console.WriteLine("Чисел больше 100 нет");
            }

            List<string> words = new List<string> { "кот", "собака", "попугай", "кролик", "слон" };
            Console.WriteLine();
            Console.WriteLine("Слова: " + string.Join(", ", words));

            string foundWord;
            if (Finder.TryFindFirst(words, w => w.Length > 6, out foundWord))
            {
                Console.WriteLine("Первое слово длиннее 6 символов: " + foundWord);
            }

            if (Finder.TryFindFirst(words, w => w.StartsWith("к"), out foundWord))
            {
                Console.WriteLine("Первое слово на букву к: " + foundWord);
            }

            if (!Finder.TryFindFirst(words, w => w.StartsWith("я"), out foundWord))
            {
                Console.WriteLine("Слов на букву я нет");
            }

            Console.WriteLine();
            Console.WriteLine("Встроенный List.Find для первого четного: " + numbers.Find(isEven));
            Console.WriteLine();
        }

        static bool IsGreaterThan20(int n)
        {
            return n > 20;
        }

        static void RunTask2()
        {
            Console.WriteLine("Задание 2 Чат с событием NewMessage");
            Console.WriteLine();

            Chat chat = new Chat("Группа");
            User alice = new User("Анна");
            User bob = new User("Борис");
            User carl = new User("Виктор");

            chat.SendMessage("Система", "Чат создан");

            Console.WriteLine();
            alice.Join(chat);
            bob.Join(chat);
            carl.Join(chat);

            chat.SendMessage("Анна", "Всем привет");

            Console.WriteLine();
            bob.Leave(chat);

            chat.SendMessage("Виктор", "Борис ты меня слышишь");

            Console.WriteLine();
            carl.Leave(chat);

            chat.SendMessage("Анна", "Остались только я");

            Console.WriteLine();
            bob.Join(chat);

            chat.SendMessage("Борис", "Я снова в чате");

            Console.WriteLine();
            Console.WriteLine("Итого получено сообщений");
            Console.WriteLine("  " + alice.Name + ": " + alice.ReceivedCount);
            Console.WriteLine("  " + bob.Name + ": " + bob.ReceivedCount);
            Console.WriteLine("  " + carl.Name + ": " + carl.ReceivedCount);
        }
    }
}