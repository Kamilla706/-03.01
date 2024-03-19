using System;
using System.IO;

namespace ConsoleApp129
{
    internal class Options
    {
        static int A = 10; //wall
        static int B = 50; //enemy
        static int C = 15;  //tree

        static public void Optoins()
        {
            int CheckMenu = 1;
            bool escape = true;
            while (escape == true)
            {
                Console.Clear();
                ConsoleKey key;
                MenuRenderer(CheckMenu);
                switch (key = Console.ReadKey().Key)
                {
                    case ConsoleKey.UpArrow:
                        CheckMenu -= 1;
                        break;
                    case ConsoleKey.DownArrow:
                        CheckMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        switch (CheckMenu)
                        {
                            case 1:
                                Console.SetCursorPosition(22, 21);
                                Console.Write("Введите процент для спавна врагов: ");
                               
                                Igil(ref B, ref A, ref C);
                                Console.Clear();
                                break;
                            case 2:
                                Console.SetCursorPosition(22, 21);
                                Console.Write("Введите процент для спавна стен: ");
                               
                                Igil(ref A, ref B, ref C);
                                Console.Clear();
                                break;
                            case 3:
                                Console.SetCursorPosition(22, 21);
                                Console.Write("Введите процент для спавна деревьев: ");
                                
                                Igil(ref C, ref A, ref B);
                                Console.Clear();
                                break;
                        }
                        break;
                    case ConsoleKey.Escape:
                        escape = false;
                        break;
                }
                if (CheckMenu > 3)
                {
                    CheckMenu -= 1;
                }
                else if (CheckMenu < 1)
                {
                    CheckMenu += 1;
                }
            }
        }
        static void MenuRenderer(int CheckMenu)
        {
            string filePath = "Options_Enemy.txt";
            switch (CheckMenu)
            {
                case 1:
                    filePath = "Options_Enemy.txt";
                    break;
                case 2:
                    filePath = "Options_Wall.txt";
                    break;
                case 3:
                    filePath = "Options_Tree.txt";
                    break;
            }
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }

        static void Igil(ref int value, ref int value1, ref int value2)
        {
            value = int.Parse(Console.ReadLine());
            if(value> 100- (value1 + value2))
            {
                value = 100 - (value1 + value2);
            }
        }


        public static (int,int,int) Opchens()
        {
            return (A, B, C);
        }
      
    }
}