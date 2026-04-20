using System;
using System.Diagnostics;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс отвечает за генерацию и передвижение по карте, а также взаимодействие с картой.
    /// </summary>
    public class Map
    {
        readonly Random rand = new Random();
        readonly MapPersistenceService persistenceService = new MapPersistenceService();
        readonly Player asuka = new Player();
        MapObject[,] map = new MapObject[25, 25];

        /// <summary>
        /// Метод для генерации игровой карты.
        /// </summary>
        public void Map_generation()
        {
            for (int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    int randomNumber = this.rand.Next(100);
                    this.map[i, j] = new Field();

                    if (randomNumber > 0 && randomNumber < Options.Opchens().Item1)
                    {
                        this.map[i, j] = new Wall();
                    }

                    if (randomNumber > Options.Opchens().Item1 && randomNumber < Options.Opchens().Item2)
                    {
                        this.map[i, j] = new Enemy(i, j);
                    }

                    if (randomNumber > 0 && randomNumber < 2)
                    {
                        this.map[i, j] = new Trader(i, j);
                    }

                    if (randomNumber > Options.Opchens().Item2 && randomNumber < Options.Opchens().Item3)
                    {
                        this.map[i, j] = new Tree();
                    }

                    if (i == this.map.GetLength(0) / 2 && j == this.map.GetLength(1) / 2)
                    {
                        this.map[i, j] = new Hero(i, j);
                    }
                }
            }
        }

        /// <summary>
        /// Отображение сгенерированной карты в консоли.
        /// </summary>
        public void Drawing_the_map()
        {
            for (int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    Console.Write(this.map[i, j].Rendering_on_the_map() + " ");
                    Console.ResetColor();
                }

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Передвижение врагов и торговцев по игровой карте.
        /// </summary>
        public void MovePersons()
        {
            MapObject[,] newMap = new MapObject[this.map.GetLength(0), this.map.GetLength(1)];
            Array.Copy(this.map, newMap, this.map.Length);

            this.MoveCharactersOfType<Enemy>(newMap);
            this.MoveCharactersOfType<Trader>(newMap);

            Array.Copy(newMap, this.map, this.map.Length);
        }

        /// <summary>
        /// Передвижение персонажа пользователя и взаимодействие с игровыми объектами.
        /// </summary>
        /// <param name="key">Нажатие пользователя на клавиатуре.</param>
        public void MovePersons(ConsoleKey key)
        {
            MapObject[,] newMap = new MapObject[this.map.GetLength(0), this.map.GetLength(1)];
            Array.Copy(this.map, newMap, this.map.Length);

            for (int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    if (this.map[i, j] is Hero)
                    {
                        int newX = i;
                        int newY = j;
                        this.ApplyHeroMovement(key, i, j, ref newX, ref newY);

                        if (newMap[newX, newY] is Enemy)
                        {
                            BattleResult battleResult = this.asuka.PlayerMenu();
                            if (battleResult == BattleResult.EnemyDefeated)
                            {
                                newMap[newX, newY] = new Field();
                                if (this.EnemyCount() <= 1)
                                {
                                    this.EndGame();
                                }
                            }
                        }
                        else if (newMap[newX, newY] is Trader)
                        {
                            this.asuka.Trader_Menu();
                            Console.Clear();
                        }
                        else if (newMap[newX, newY] is Field)
                        {
                            newMap[newX, newY] = this.map[i, j];
                            newMap[i, j] = new Field();
                        }
                    }
                }
            }

            Array.Copy(newMap, this.map, this.map.Length);
        }

        /// <summary>
        /// Открывает концовку игры и закрывает программу.
        /// </summary>
        void EndGame()
        {
            Console.Clear();
            Process.Start(new ProcessStartInfo(@"EndGame.jpg") { UseShellExecute = true });
            Environment.Exit(0);
        }

        /// <summary>
        /// Сохраняет игру в файл.
        /// </summary>
        public void SaveGame()
        {
            this.persistenceService.SaveGame("Save.bin", "Objects.bin", this.map, Player.SaveObjects());
            Console.SetCursorPosition(0, 25);
            Console.Write("Игра сохранена");
            Console.ReadKey();
            Console.Clear();
        }

        /// <summary>
        /// Загружает игру из файла.
        /// </summary>
        public void LoadGame()
        {
            MapObject[,] loadedMap = this.persistenceService.LoadMap("Save.bin");
            SavesObject loadedObjects = this.persistenceService.LoadPlayerState("Objects.bin");
            Player.LoadObjects(loadedObjects);
            Array.Copy(loadedMap, this.map, loadedMap.Length);
        }

        /// <summary>
        /// Подсчёт врагов на карте.
        /// </summary>
        /// <returns>Количество врагов на карте.</returns>
        int EnemyCount()
        {
            int counter = 0;
            for (int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    if (this.map[i, j] is Enemy)
                    {
                        counter++;
                    }
                }
            }

            return counter;
        }

        /// <summary>
        /// Перемещает все объекты выбранного типа.
        /// </summary>
        /// <typeparam name="T">Тип перемещаемого объекта.</typeparam>
        /// <param name="newMap">Карта-копия для безопасного обновления позиций.</param>
        void MoveCharactersOfType<T>(MapObject[,] newMap)
            where T : MapObject
        {
            for (int i = 0; i < this.map.GetLength(0); i++)
            {
                for (int j = 0; j < this.map.GetLength(1); j++)
                {
                    if (this.map[i, j] is T)
                    {
                        this.TryMoveCharacter(newMap, i, j);
                    }
                }
            }
        }

        /// <summary>
        /// Пробует переместить персонажа на соседнюю клетку.
        /// </summary>
        /// <param name="newMap">Карта-копия.</param>
        /// <param name="positionX">Текущая координата X.</param>
        /// <param name="positionY">Текущая координата Y.</param>
        void TryMoveCharacter(MapObject[,] newMap, int positionX, int positionY)
        {
            int direction = this.rand.Next(4);
            int newX = positionX;
            int newY = positionY;

            switch (direction)
            {
                case 0:
                    newX = (positionX - 1 + this.map.GetLength(0)) % this.map.GetLength(0);
                    break;
                case 1:
                    newX = (positionX + 1) % this.map.GetLength(0);
                    break;
                case 2:
                    newY = (positionY - 1 + this.map.GetLength(1)) % this.map.GetLength(1);
                    break;
                case 3:
                    newY = (positionY + 1) % this.map.GetLength(1);
                    break;
            }

            if (newMap[newX, newY] is Field)
            {
                newMap[newX, newY] = this.map[positionX, positionY];
                newMap[positionX, positionY] = new Field();
            }
        }

        /// <summary>
        /// Вычисляет новое положение героя.
        /// </summary>
        /// <param name="key">Нажатая клавиша.</param>
        /// <param name="positionX">Текущая координата X.</param>
        /// <param name="positionY">Текущая координата Y.</param>
        /// <param name="newX">Новая координата X.</param>
        /// <param name="newY">Новая координата Y.</param>
        void ApplyHeroMovement(ConsoleKey key, int positionX, int positionY, ref int newX, ref int newY)
        {
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    newX = (positionX - 1 + this.map.GetLength(0)) % this.map.GetLength(0);
                    break;
                case ConsoleKey.DownArrow:
                    newX = (positionX + 1) % this.map.GetLength(0);
                    break;
                case ConsoleKey.LeftArrow:
                    newY = (positionY - 1 + this.map.GetLength(1)) % this.map.GetLength(1);
                    break;
                case ConsoleKey.RightArrow:
                    newY = (positionY + 1) % this.map.GetLength(1);
                    break;
                case ConsoleKey.F5:
                    this.SaveGame();
                    break;
                case ConsoleKey.Tab:
                    this.asuka.Player_Inventory();
                    break;
            }
        }
    }
}
