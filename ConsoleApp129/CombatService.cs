using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Результат завершения боя.
    /// </summary>
    internal enum BattleResult
    {
        EnemyDefeated,
        Escaped,
        PlayerDied,
    }

    /// <summary>
    /// Класс для управления боевой системой.
    /// </summary>
    internal class CombatService
    {
        readonly PlayerState state;
        readonly Random random;
        readonly InventoryService inventoryService;

        /// <summary>
        /// Инициализирует новый экземпляр класса боевой системы.
        /// </summary>
        /// <param name="state">Текущее состояние игрока.</param>
        /// <param name="random">Генератор случайных чисел.</param>
        /// <param name="inventoryService">Сервис инвентаря.</param>
        public CombatService(PlayerState state, Random random, InventoryService inventoryService)
        {
            this.state = state;
            this.random = random;
            this.inventoryService = inventoryService;
        }

        /// <summary>
        /// Запускает бой с врагом.
        /// </summary>
        /// <returns>Результат боя.</returns>
        public BattleResult StartBattle()
        {
            InitializeEnemy();
            int checkMenu = 1;

            while (state.EnemyHP > 0)
            {
                if (state.PlayerHP <= 0)
                {
                    return BattleResult.PlayerDied;
                }

                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"Здоровье игрока: {state.PlayerHP}, Здоровье врага {state.EnemyHP}");
                RenderMenu(checkMenu);

                switch (Console.ReadKey().Key)
                {
                    case ConsoleKey.LeftArrow:
                        checkMenu = Math.Max(1, checkMenu - 1);
                        break;
                    case ConsoleKey.RightArrow:
                        checkMenu = Math.Min(3, checkMenu + 1);
                        break;
                    case ConsoleKey.Enter:
                        BattleResult battleResult = HandleSelectedAction(checkMenu);
                        if (battleResult == BattleResult.Escaped || battleResult == BattleResult.PlayerDied || state.EnemyHP <= 0)
                        {
                            return battleResult == BattleResult.PlayerDied ? BattleResult.PlayerDied : (state.EnemyHP <= 0 ? BattleResult.EnemyDefeated : BattleResult.Escaped);
                        }
                        break;
                    case ConsoleKey.Tab:
                        inventoryService.ShowInventory();
                        break;
                }
            }

            return BattleResult.EnemyDefeated;
        }

        /// <summary>
        /// Выполняет действие, выбранное игроком в бою.
        /// </summary>
        /// <param name="selectedMenuItem">Выбранный пункт меню.</param>
        /// <returns>Результат выполненного действия.</returns>
        BattleResult HandleSelectedAction(int selectedMenuItem)
        {
            switch (selectedMenuItem)
            {
                case 1:
                    ExecuteAttack();
                    return state.PlayerHP <= 0 ? BattleResult.PlayerDied : BattleResult.EnemyDefeated;
                case 2:
                    return ExecutePeaceAction();
                default:
                    Console.Clear();
                    return BattleResult.Escaped;
            }
        }

        /// <summary>
        /// Инициализирует характеристики врага перед началом боя.
        /// </summary>
        void InitializeEnemy()
        {
            state.EnemyArmor = random.Next(7, 21);
            state.EnemyHP = random.Next(1, 10);
        }

        /// <summary>
        /// Отрисовывает меню боя.
        /// </summary>
        /// <param name="selectedMenuItem">Выбранный пункт меню.</param>
        void RenderMenu(int selectedMenuItem)
        {
            string filePath = "Attack.txt";
            switch (selectedMenuItem)
            {
                case 2:
                    filePath = "Peac.txt";
                    break;
                case 3:
                    filePath = "Away.txt";
                    break;
            }

            ConsoleRenderer.RenderFromFile(filePath);
        }

        /// <summary>
        /// Выполняет обычную атаку игрока и ответную атаку врага.
        /// </summary>
        void ExecuteAttack()
        {
            int d20 = random.Next(1, 21);
            int d6 = random.Next(1, 7);
            Console.WriteLine($"Класс брони врага: {state.EnemyArmor}, вы рвётесь в бой и выбрасываете: {d20}\nНажимайте для продолжения");

            if (d20 >= state.EnemyArmor)
            {
                state.EnemyHP -= d6;
                Console.WriteLine($"Вы пробиваете броню врага и наносите ему {d6} урона, у него {state.EnemyHP} здоровья.");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Броня не пробита(");
                Console.ReadKey();
            }

            if (state.EnemyHP > 0)
            {
                d20 = random.Next(1, 21);
                d6 = random.Next(1, 5);
                if (d20 >= state.PlayerArmor)
                {
                    state.PlayerHP -= d6;
                    Console.WriteLine($"Олег Жопомордов нападает на вас и наносит {d6} урона. У вас {state.PlayerHP} здоровья.");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Олег не попадает по вам.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine("Вы победили врага и получаете + 2 хп и + 3 монетки");
                state.Coins += 3;
                state.PlayerHP += 2;
                Console.ReadKey();
            }

            Console.Clear();
        }

        /// <summary>
        /// Выполняет действие пощады или отхода.
        /// </summary>
        /// <returns>Результат действия.</returns>
        BattleResult ExecutePeaceAction()
        {
            int enemyCube = random.Next(1, 21);
            int playerCubeFirst = random.Next(1, 21);
            int playerCubeSecond = random.Next(1, 21);

            Console.WriteLine("Проверка на успех: " + enemyCube);
            Console.WriteLine("1.Бросить кубик\n2.Использовать бонус(2 кубика и - 1хп)\n3.Уйти");
            int choice = InputHelper.ReadIntInRange("Выберите действие: ", 1, 3);

            switch (choice)
            {
                case 1:
                    Console.WriteLine($"Вы выбросили {playerCubeFirst}");
                    if (playerCubeFirst > enemyCube)
                    {
                        Console.WriteLine("Вы успешно сбежали! Нажмите для продолжения");
                        Console.ReadKey();
                        state.EnemyHP = 0;
                        Console.Clear();
                        return BattleResult.EnemyDefeated;
                    }

                    state.PlayerHP -= 1;
                    Console.WriteLine("Ха, неудача(((. Нажмите для продолжения");
                    Console.ReadKey();
                    Console.Clear();
                    return state.PlayerHP <= 0 ? BattleResult.PlayerDied : BattleResult.EnemyDefeated;
                case 2:
                    Console.WriteLine($"Вы выбросили {playerCubeFirst} и {playerCubeSecond}");
                    state.PlayerHP -= 1;
                    Console.WriteLine($"Вам выпали числа {playerCubeFirst} + {playerCubeSecond}. Ваш шанс: {playerCubeFirst + playerCubeSecond}");
                    if (playerCubeFirst + playerCubeSecond > enemyCube)
                    {
                        Console.WriteLine("Вы успешно пощадили врага и получили + 1 монету");
                        state.Coins += 1;
                        state.EnemyHP = 0;
                        Console.WriteLine("Нажмите для продолжения...");
                        Console.ReadKey();
                        Console.Clear();
                        return BattleResult.EnemyDefeated;
                    }

                    Console.WriteLine("Неудача. Нажмите любую кнопку...");
                    Console.ReadKey();
                    Console.Clear();
                    return state.PlayerHP <= 0 ? BattleResult.PlayerDied : BattleResult.EnemyDefeated;
                default:
                    if (state.PlayerHP > 1)
                    {
                        state.PlayerHP -= 1;
                    }

                    Console.WriteLine($"Затаившись в кустах вы переждали врага. - 1 хп, но нашли монетку + 1\nЗдоровье игрока {state.PlayerHP}\nДля продолжения нажмите кнопку");
                    state.Coins += 1;
                    Console.ReadKey();
                    Console.Clear();
                    return BattleResult.Escaped;
            }
        }
    }
}
