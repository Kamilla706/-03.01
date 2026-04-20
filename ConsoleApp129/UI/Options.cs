using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс отвечает за меню настроек и настройку генерации карты с изменёнными значениями.
    /// </summary>
    public class Options
    {
        static int wallSpawn_Chance = 12;
        static int enemySpawn_Chance = 15;
        static int treeSpawn_Chance = 20;

        /// <summary>
        /// Открывает меню настроек.
        /// </summary>
        public static void Optoins()
        {
            int checkMenu = 1;
            bool escape = false;

            while (!escape)
            {
                Console.Clear();
                MenuRenderer(checkMenu);

                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.UpArrow:
                        checkMenu -= 1;
                        break;
                    case ConsoleKey.DownArrow:
                        checkMenu += 1;
                        break;
                    case ConsoleKey.Enter:
                        UpdateChance(checkMenu);
                        break;
                    case ConsoleKey.Escape:
                        escape = true;
                        break;
                }

                if (checkMenu > 3)
                {
                    checkMenu = 3;
                }
                else if (checkMenu < 1)
                {
                    checkMenu = 1;
                }
            }
        }

        /// <summary>
        /// Отрисовывает интерфейс меню настроек.
        /// </summary>
        /// <param name="checkMenu">Выбранный пункт меню.</param>
        static void MenuRenderer(int checkMenu)
        {
            ConsoleRenderer.RenderFromFile(GetMenuFilePath(checkMenu));
        }

        /// <summary>
        /// Метод для расчёта правильных процентов шанса генерации.
        /// </summary>
        /// <param name="value">Изменяемое значение шанса.</param>
        /// <param name="value1">Первое дополнительное значение.</param>
        /// <param name="value2">Второе дополнительное значение.</param>
        static void Calc_Chance(ref int value, ref int value1, ref int value2)
        {
            int maxValue = 100 - (value1 + value2);
            if (maxValue < 0)
            {
                throw new OptionsException("Сумма остальных значений превышает допустимый предел.");
            }

            value = InputHelper.ReadIntInRange(string.Empty, 0, maxValue);
        }

        /// <summary>
        /// Возвращает шансы генерации объектов.
        /// </summary>
        /// <returns>Кортеж с шансами генерации.</returns>
        public static (int, int, int) Opchens()
        {
            return (wallSpawn_Chance, enemySpawn_Chance, treeSpawn_Chance);
        }

        /// <summary>
        /// Обновляет выбранный шанс генерации.
        /// </summary>
        /// <param name="checkMenu">Выбранный пункт меню.</param>
        static void UpdateChance(int checkMenu)
        {
            try
            {
                switch (checkMenu)
                {
                    case 1:
                        Console.SetCursorPosition(22, 21);
                        Console.Write("Введите процент для спавна врагов: ");
                        Calc_Chance(ref enemySpawn_Chance, ref wallSpawn_Chance, ref treeSpawn_Chance);
                        break;
                    case 2:
                        Console.SetCursorPosition(22, 21);
                        Console.Write("Введите процент для спавна стен: ");
                        Calc_Chance(ref wallSpawn_Chance, ref enemySpawn_Chance, ref treeSpawn_Chance);
                        break;
                    case 3:
                        Console.SetCursorPosition(22, 21);
                        Console.Write("Введите процент для спавна деревьев: ");
                        Calc_Chance(ref treeSpawn_Chance, ref wallSpawn_Chance, ref enemySpawn_Chance);
                        break;
                }
            }
            catch (OptionsException exception)
            {
                Console.WriteLine(exception.ToString());
                ConsoleRenderer.WaitForContinue();
            }

            Console.Clear();
        }

        /// <summary>
        /// Возвращает путь к экрану меню настроек.
        /// </summary>
        /// <param name="checkMenu">Выбранный пункт меню.</param>
        /// <returns>Путь к файлу экрана.</returns>
        private static string GetMenuFilePath(int checkMenu)
        {
            switch (checkMenu)
            {
                case 1:
                    return "Options_Enemy.txt";
                case 2:
                    return "Options_Wall.txt";
                case 3:
                    return "Options_Tree.txt";
                default:
                    return "Options_Enemy.txt";
            }
        }
    }
}
