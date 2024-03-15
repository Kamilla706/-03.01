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

            while (true)
            {
                Console.Clear();
                map.Drawing_the_map();
                map.MovePersons();
                key = Console.ReadKey().Key;
                map.MovePersons(key);
            }
        }
    }
}