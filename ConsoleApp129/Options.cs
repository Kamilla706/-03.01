using System;
using System.IO;

namespace ConsoleApp129
{
    internal class Options
    {
        static int WallSpawn_Chance = 12; //шансы для спавна стен
        static int EnemySpawn_Chance = 15; //шансы для спавна врагов
        static int TreeSpawn_Chance = 20;  //шансы для спавна деревьев

        static public void Optoins()
        {
            int CheckMenu = 1;
            bool escape = true;
            while (escape == true)
            {
                Console.Clear();
                ConsoleKey key;
                MenuRenderer(CheckMenu); //отрисовка меню
                switch (key = Console.ReadKey().Key)
                {
                    case ConsoleKey.UpArrow:
                        CheckMenu -= 1;
                        break;
                    case ConsoleKey.DownArrow:
                        CheckMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        try
                        {
                            switch (CheckMenu)
                            {
                                case 1:
                                    Console.SetCursorPosition(22, 21);
                                    Console.Write("Введите процент для спавна врагов: ");
                                    Calc_Chance(ref EnemySpawn_Chance, ref WallSpawn_Chance, ref TreeSpawn_Chance); //метод для расчёта шансов
                                    Console.Clear();
                                    break;
                                case 2:
                                    Console.SetCursorPosition(22, 21);
                                    Console.Write("Введите процент для спавна стен: ");
                                    Calc_Chance(ref WallSpawn_Chance, ref EnemySpawn_Chance, ref TreeSpawn_Chance);
                                    Console.Clear();
                                    break;
                                case 3:
                                    Console.SetCursorPosition(22, 21);
                                    Console.Write("Введите процент для спавна деревьев: ");
                                    Calc_Chance(ref TreeSpawn_Chance, ref WallSpawn_Chance, ref EnemySpawn_Chance);
                                    Console.Clear();
                                    break;
                            }
                        }
                        catch (OptionsException e ) when (e.InnerException != null){
                            Console.WriteLine( e.ToString());
                            Console.ReadKey();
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

        static void Calc_Chance(ref int value, ref int value1, ref int value2) //метод расчёта шансов
        {
            try // поиск исключений в расчётах
            {
                value = int.Parse(Console.ReadLine());
                if (value > 100 - (value1 + value2))
                {
                    value = 100 - (value1 + value2);
                }
            }
            catch (OverflowException of)//вывод результата исключения
            {
                throw new OptionsException("Info", of);
            }
        }

        public static (int,int,int) Opchens() //метод возвращения шансов
        {
            return (WallSpawn_Chance, EnemySpawn_Chance, TreeSpawn_Chance);
        }     
    }
}