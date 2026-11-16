using System;

namespace Advanced1_StringVsObjectParadox
{
    class NumberHolder
    {
        public int Value;
        public NumberHolder(int value) => Value = value;
        public override string ToString() => Value.ToString();
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Ч1 строки\n");

            string original = "text";
            string copy = original;
            Console.WriteLine($"До: original = {original}, copy = {copy}");

            copy += "!"; // не меняет старую строку, а создаёт новую
            Console.WriteLine($"После: original = {original}, copy = {copy}");

            Console.WriteLine("Ч2 изменяемый объект с числом\n");

            NumberHolder originalHolder = new NumberHolder(10);
            NumberHolder copyHolder = originalHolder; // ссылка на тот же объект
            Console.WriteLine($"До original = {originalHolder}, copy = {copyHolder}");

            copyHolder.Value += 1; // меняем сам объект, а не создаём новый
            Console.WriteLine($"После original = {originalHolder}, copy = {copyHolder}");
        }
    }
}