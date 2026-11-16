using System;

namespace Advanced3_BoxingReferenceSharing
{
    class Program
    {
        static void Main()
        {
            int x = 5;
            object obj1 = x; // упаковка - копия x в куче
            object obj2 = obj1; // копия ссылки, объект тот же

            Console.WriteLine($"x = {x}, obj1 = {obj1}, obj2 = {obj2}");

            x = 10;
            Console.WriteLine($"obj1 = {obj1}, obj2 = {obj2}");

            int y = (int)obj1; // распаковка - новая копия
            y = 50;
            Console.WriteLine($"Распаковали в y и изменили: y = {y}");
            Console.WriteLine($"obj1 = {obj1}");
        }
    }
}