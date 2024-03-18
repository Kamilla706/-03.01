using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp129
{
    internal class MainMenu
    {
        public void StartMenu()
        {
            Console.WriteLine("Welcome\n\n1.Start game\n2.Exit");
            int answer = int.Parse(Console.ReadLine());
            switch (answer)
            {
                case 1:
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
                    Environment.Exit(0);
                    break;
            }
        }
    }
}
