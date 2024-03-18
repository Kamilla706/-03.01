using System;
using System.IO;

namespace ConsoleApp129
{
    internal class MainMenu
    {
        public void StartMenu()
        {
            int CheckMenu = 1;
            while (true)
            {
                Console.Clear();
                ConsoleKey key2;
                MenuRender(CheckMenu);
                switch (key2 = Console.ReadKey().Key)
                {
                    case ConsoleKey.LeftArrow:
                        CheckMenu -= 1;
                        break;
                    case ConsoleKey.RightArrow:
                        CheckMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        switch (CheckMenu)
                        {
                            case 1:
                                Game();
                                break;
                            case 2:
                                Load();
                                break;
                            case 3:
                                Save();
                                break;
                            case 4:
                                Options();
                                break;
                            case 5:
                                Environment.Exit(0);
                                break;
                        }
                        break;
                }
            }
        }
        void MenuRender(int CheckMenu)
        {
            string filePath = "Load_Button.txt";
            switch (CheckMenu)
            {
                case 1:
                    filePath = "Start_Button.txt";
                    break;
                case 2:
                    filePath = "Load_Button.txt";
                    break;
                case 3:
                    filePath = "Save_Button.txt";
                    break;
                case 4:
                    filePath = "Options_Button.txt";
                    break;
                case 5:
                    filePath = "Exit_Button.txt";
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
        void Game()
        {
            Console.Clear();
            Map map = new Map();
            ConsoleKey key;
            map.Map_generation();
            while ((key = Console.ReadKey().Key) != ConsoleKey.Escape)
            {
                Console.SetCursorPosition(0, 0);
                map.MovePersons();
                map.MovePersons(key);
                map.Drawing_the_map();
            }
        }
        void Save()
        {

        }
        void Load()
        {

        }
        void Options()
        {

        }
    }
}
