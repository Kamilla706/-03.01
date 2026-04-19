using System;
using System.IO;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для работы главного меню.
    /// </summary>
    internal class MainMenu
    {
        readonly Map map = new Map();

        /// <summary>
        /// Взаимодействие главного меню и пользователя.
        /// </summary>
        public void StartMenu()
        {
            map.Map_generation();
            int checkMenu = 1;

            while (true)
            {
                Console.Clear();
                MenuRender(checkMenu);

                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.LeftArrow:
                        checkMenu -= 1;
                        break;
                    case ConsoleKey.RightArrow:
                        checkMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        ExecuteMenuAction(checkMenu);
                        break;
                }

                if (checkMenu > 4)
                {
                    checkMenu = 4;
                }
                else if (checkMenu < 1)
                {
                    checkMenu = 1;
                }
            }
        }

        /// <summary>
        /// Отрисовывает интерфейс главного меню.
        /// </summary>
        /// <param name="checkMenu">Хранит выбранный пользователем вариант.</param>
        void MenuRender(int checkMenu)
        {
            ConsoleRenderer.RenderFromFile(GetMenuFilePath(checkMenu));
        }

        /// <summary>
        /// Запускает игровой цикл.
        /// </summary>
        void Start_Game()
        {
            Console.Clear();
            ConsoleKey key;
            map.Drawing_the_map();
            while ((key = Console.ReadKey().Key) != ConsoleKey.Escape)
            {
                Console.SetCursorPosition(0, 0);
                map.MovePersons();
                map.MovePersons(key);
                map.Drawing_the_map();
            }
        }

        /// <summary>
        /// Загружает игру из файлов сохранения.
        /// </summary>
        void Load()
        {
            try
            {
                map.LoadGame();
                Start_Game();
            }
            catch (IOException)
            {
                Console.WriteLine("Файлы сохранения не найдены или повреждены.");
                ConsoleRenderer.WaitForContinue();
            }
        }

        /// <summary>
        /// Открывает меню настроек генерации карты.
        /// </summary>
        void Option()
        {
            Options.Optoins();
            map.Map_generation();
        }

        /// <summary>
        /// Выполняет выбранное действие меню.
        /// </summary>
        /// <param name="checkMenu">Номер выбранного пункта.</param>
        void ExecuteMenuAction(int checkMenu)
        {
            switch (checkMenu)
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
        }

        /// <summary>
        /// Возвращает путь к экрану выбранного пункта меню.
        /// </summary>
        /// <param name="checkMenu">Текущий выбранный пункт.</param>
        /// <returns>Путь к файлу экрана.</returns>
        static string GetMenuFilePath(int checkMenu)
        {
            switch (checkMenu)
            {
                case 1:
                    return "Start_Button.txt";
                case 2:
                    return "Load_Button.txt";
                case 3:
                    return "Options_Button.txt";
                case 4:
                    return "Exit_Button.txt";
                default:
                    return "Load_Button.txt";
            }
        }
    }
}
