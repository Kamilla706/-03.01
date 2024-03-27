using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Diagnostics;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс отвечает генерацию и передвижение по карте, а также взаимодействие с картой
    /// </summary>
    internal class Map
    {
        Random rand = new Random(); 
        MapObject[,] map = new MapObject[25, 25]; //создание игровой карты
        Player asuka = new Player(); //создание класса игрока
        /// <summary>
        /// метод для генерации игровой карты
        /// </summary>
        public void Map_generation() //метод генерации карты
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    int Random_Number = rand.Next(100);
                    map[i, j] = new Field();

                    if (Random_Number > 0 && Random_Number < Options.Opchens().Item1) //расставление объектов на карте
                    {
                        map[i, j] = new Wall();
                    }
                    if (Random_Number > Options.Opchens().Item1 && Random_Number < Options.Opchens().Item2)
                    {
                        map[i, j] = new Enemy(i, j);
                    }
                    if (Random_Number > 0 && Random_Number < 2)
                    {
                        map[i, j] = new Trader(i, j);
                    }
                    if (Random_Number > Options.Opchens().Item2 && Random_Number < Options.Opchens().Item3)
                    {
                        map[i, j] = new Tree();
                    }
                    if (i == map.GetLength(0) / 2 && j == map.GetLength(1) / 2)
                    {
                        map[i, j] = new Hero(i, j);
                    }
                }
            }
        }
        /// <summary>
        /// отображение сгенерированной карты в консоли
        /// </summary>
        public void Drawing_the_map() //метод отрисовки карты
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    Console.Write(map[i, j].Rendering_on_the_map() + " ");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
        /// <summary>
        /// передвижение врагов и торговцев по игровой карте
        /// </summary>
        public void MovePersons() //метод перемещения врагов
        {
            MapObject[,] newMap = new MapObject[map.GetLength(0), map.GetLength(1)];   
            Array.Copy(map, newMap, map.Length);

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (map[i, j] is Enemy) //перемещение врагов
                    {                            
                        int direction = rand.Next(4); //выбор направления перемещения
                        int newX = i, newY = j; //координаты перемещения
                        switch (direction)
                        {
                            case 0:
                                newX = (i - 1 + map.GetLength(0)) % map.GetLength(0);
                                break;
                            case 1:
                                newX = (i + 1) % map.GetLength(0);
                                break;
                            case 2:
                                newY = (j - 1 + map.GetLength(1)) % map.GetLength(1);
                                break;
                            case 3: 
                                newY = (j + 1) % map.GetLength(1);
                                break;
                        }
                        if (newMap[newX, newY] is Field) //проверка пусто ли новое место
                        {
                            newMap[newX, newY] = map[i, j];
                            newMap[i, j] = new Field();
                        }
                    }
                    if (map[i, j] is Trader) //перемещение торговцев
                    {
                        int direction = rand.Next(4);
                        int newX = i, newY = j; //координаты перемещения
                        switch (direction)
                        {
                            case 0:
                                newX = (i - 1 + map.GetLength(0)) % map.GetLength(0);
                                break;
                            case 1:
                                newX = (i + 1) % map.GetLength(0);
                                break;
                            case 2:
                                newY = (j - 1 + map.GetLength(1)) % map.GetLength(1);
                                break;
                            case 3:
                                newY = (j + 1) % map.GetLength(1);
                                break;
                        }
                        if (newMap[newX, newY] is Field) //проверка пусто ли новое место
                        {
                            newMap[newX, newY] = map[i, j];
                            newMap[i, j] = new Field();
                        }
                    }
                }
            }                
                Array.Copy(newMap, map, map.Length);
        }
        /// <summary>
        /// передвижение персонажа пользователя и взаимодействие с игровыми объектами
        /// </summary>
        /// <param name="key">получает нажатие пользователя на клавиатуре</param>
        public void MovePersons(ConsoleKey key) //передвижение игрока
        {            
            MapObject[,] newMap = new MapObject[map.GetLength(0), map.GetLength(1)];            
            Array.Copy(map, newMap, map.Length);

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (map[i, j] is Hero)
                    {
                        int newX = i, newY = j;
                        switch (key)
                        {
                            case ConsoleKey.UpArrow: 
                                newX = (i - 1 + map.GetLength(0)) % map.GetLength(0);
                                break;
                            case ConsoleKey.DownArrow: 
                                newX = (i + 1) % map.GetLength(0);
                                break;
                            case ConsoleKey.LeftArrow: 
                                newY = (j - 1 + map.GetLength(1)) % map.GetLength(1);
                                break;
                            case ConsoleKey.RightArrow:
                                newY = (j + 1) % map.GetLength(1);
                                break;
                            case ConsoleKey.F5:
                                SaveGame();
                                break;
                            case ConsoleKey.Tab:
                                asuka.Player_Inventory();
                                break;
                        }
                        if (newMap[newX, newY] is Enemy) //вызов сражения при наступании на врага
                        {
                            asuka.PlayerMenu();
                            newMap[newX, newY] = new Field();
                            if (EnemyCount() <= 1) //проверка на количество врагов
                            {
                                EndGame(); //метод конца игры
                            }
                        }
                        else if (newMap[newX, newY] is Trader)
                        {
                            asuka.Trader_Menu(); //вызов метода торговли
                            Console.Clear();
                        }
                        else if (newMap[newX, newY] is Field)
                        {
                            newMap[newX, newY] = map[i, j];
                            newMap[i, j] = new Field();
                        }
                    }
                }
            }
            Array.Copy(newMap, map, map.Length);
        }
        /// <summary>
        /// открывает концовку игры и закрывает программу
        /// </summary>
        void EndGame() //метод конца игры
        {
            Console.Clear();
            Process.Start(new ProcessStartInfo(@"EndGame.jpg") { UseShellExecute = true} ); //запуск процесса открытия фото с помощью стандартного приложения
            Environment.Exit(0); //закрытие игры
        }
        /// <summary>
        /// сохранение сериализованных объектов в файл
        /// </summary>
        public void SaveGame() //метод сохранения игры
        {
            Serialize("Save.bin", map);
            SerializationHelper.SerializeObject((SavesObject)Player.SaveObjects(), "Objects.bin"); //сохранение переменных
            Console.SetCursorPosition(0, 25);
            Console.Write("Игра сохранена");
            Console.ReadKey();
            Console.Clear();
        }
        /// <summary>
        /// загрузка дессериализованных объектов из файла в программу
        /// </summary>
        public void LoadGame() //метод загрузки игры
        {
            MapObject[,] LoadMap = Deserialize("Save.bin"); //загрузка сохранения
            SavesObject NewObjects = SerializationHelper.DeserializeObject<SavesObject>("Objects.bin"); //загрузка переменных
            Player.LoadObjects(NewObjects); //установка значений из файла
            Array.Copy(LoadMap, map, LoadMap.Length); //отрисовка сохранения
        }
        /// <summary>
        /// сериализует игровую карту в файл
        /// </summary>
        /// <param name="fileName">хранит название файла сохранения</param>
        /// <param name="savemap">карта, которую требуется сохранить</param>
        void Serialize(string fileName, MapObject[,] savemap) //конвертация объектов карты в файл
        {
            using (FileStream stream = File.Create(fileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, savemap);
            }
        }
        /// <summary>
        /// возвращает поток данных из файла в игровую карту
        /// </summary>
        /// <param name="fileName">хранит имя десериализуемого файла</param>
        /// <returns>загруженная карта</returns>
        static MapObject[,] Deserialize (string fileName) //конвертация объектов из файла
        {
            using (FileStream stream = File.OpenRead(fileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (MapObject[,])formatter.Deserialize(stream);
            }
        }
        /// <summary>
        /// подсчёт врагов на карте
        /// </summary>
        /// <returns>количество врагов на карте</returns>
        int EnemyCount() //подсчёт врагов
        {
            int counter = 0; //счётчик врагов
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (map[i, j] is Enemy) //поиск координат врагов на карте
                    {
                        counter++; //подсчёт врагов
                    }
                }
            }
            return counter;
        }
    }
}
