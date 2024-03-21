using System;
using System.IO;

namespace ConsoleApp129
{
    internal class MainMenu
    {
        Map map = new Map(); //Создание объекта класса карты 
        public void StartMenu() //метод главного меню
        {
            map.Map_generation(); // генерация карты
            int CheckMenu = 1; // где находится пользователь в главном меню
            while (true)
            {
                Console.Clear();
                ConsoleKey key2; //считывание нажатий
                MenuRender(CheckMenu); //Отрисовка меню
                switch (key2 = Console.ReadKey().Key) //Отслеживание нажатий пользователя
                {
                    case ConsoleKey.LeftArrow:
                        CheckMenu -= 1;
                        break;
                    case ConsoleKey.RightArrow:
                        CheckMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        switch (CheckMenu) // запуск выбранной кнопки в меню
                        {
                            case 1:
                                Start_Game();
                                break;
                            case 2:
                                Load();
                                break;
                            case 3:
                                Option();
                                break;
                            case 4:
                                Environment.Exit(0);
                                break;
                        }
                        break;
                }
                if (CheckMenu > 4) //проверка что бы пользователь не вышел за границы кнопок в меню
                {
                    CheckMenu -= 1;
                }
                else if (CheckMenu < 1)
                {
                    CheckMenu += 1;
                }
            }
        }

        void MenuRender(int CheckMenu)
        {
            string filePath = "Load_Button.txt"; //загрузка картинок с меню
            switch (CheckMenu)
            {
                case 1:
                    filePath = "Start_Button.txt";
                    break;
                case 2:
                    filePath = "Load_Button.txt";
                    break;
                case 3:
                    filePath = "Options_Button.txt";
                    break;
                case 4:
                    filePath = "Exit_Button.txt";
                    break;
            }
            using (StreamReader reader = new StreamReader(filePath)) //вывод изображения
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }

        void Start_Game()
        {
            Console.Clear();
            ConsoleKey key;
            map.Drawing_the_map(); // отрисовка карты
            while ((key = Console.ReadKey().Key) != ConsoleKey.Escape)
            {
                Console.SetCursorPosition(0, 0);
                map.MovePersons(); //движение врагов
                map.MovePersons(key); //движение персонажа
                map.Drawing_the_map(); //отрисовка карты
            }
        }

        void Load()
        {
            map.LoadGame(); //загрузка игры из сохранения
            Start_Game();
        }

        void Option()
        {
            Options.Optoins(); //загрузка меню настроек
            map.Map_generation();
        }
    }
}
