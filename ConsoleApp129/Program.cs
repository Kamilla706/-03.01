using System;

namespace ConsoleApp129
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать");
            Console.Write("         .-'-.\n       /`     |__\n    /`  _.--`-,-`\n    '-|`   a '<-.   []\n       |     _|__) |=`\n        C_  `    ,_/\n          | ;----'\n");
            Console.WriteLine("1. Начать игру\n2. Титры\n3. Выход из игры");
            int answer = int.Parse(Console.ReadLine());
            switch(answer)
            {
                case 1:
                    Console.Clear();
                    Map map = new Map();
                    ConsoleKey key;
                    map.Map_generation();
                    while ((key = Console.ReadKey().Key) != ConsoleKey.Escape)
                    {
                        Console.Clear();
                        map.MovePersons();
                        map.MovePersons(key);
                        map.Drawing_the_map();
                    }
                    break;
                case 2:
                    Console.WriteLine("Разработчик: Отец фашизма и я");
                    Console.ReadKey();
                    break;
                case 3:
                    Environment.Exit(0);
                    break;
            }
            
        }
    }
}