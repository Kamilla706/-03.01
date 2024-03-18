using System;

namespace ConsoleApp129
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
        }
    }
}