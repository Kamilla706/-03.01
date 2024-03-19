using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ConsoleApp129
{
    internal class Map
    {
        Random rand = new Random();
        MapObject[,] map = new MapObject[25, 25];
        Player asuka = new Player();

        public void Map_generation()
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    int A = rand.Next(100);
                    map[i, j] = new Field();

                    if (A > 0 && A < Options.Opchens().Item1)
                    {
                        map[i, j] = new Wall();
                    }
                    if (A > Options.Opchens().Item1 && A < Options.Opchens().Item2)
                    {
                        map[i, j] = new Enemy(i, j);
                    }
                    if (A > Options.Opchens().Item2 && A < Options.Opchens().Item3)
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
        public void Drawing_the_map()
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
        
        public void MovePersons()
        {
                MapObject[,] newMap = new MapObject[map.GetLength(0), map.GetLength(1)];   
                Array.Copy(map, newMap, map.Length);

                for (int i = 0; i < map.GetLength(0); i++)
                {
                    for (int j = 0; j < map.GetLength(1); j++)
                    {
                        if (map[i, j] is Enemy)
                        {                            
                            int direction = rand.Next(4);
                            int newX = i, newY = j;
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

                            if (newMap[newX, newY] is Field)
                            {
                                newMap[newX, newY] = map[i, j];
                                newMap[i, j] = new Field();
                            }
                        }
                    }
                }                
                Array.Copy(newMap, map, map.Length);
        }
        
        public void MovePersons(ConsoleKey key)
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
                        }

                        if (newMap[newX, newY] is Enemy)
                        {
                            asuka.PlayerMenu();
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
        public void SaveGame()
        {
            Serialize("Save.bin", map);
            Console.SetCursorPosition(0, 25);
            Console.Write("Игра сохранена");
            Console.ReadKey();
            Console.Clear();
        }
        public void LoadGame()
        {
            MapObject[,] LoadMap = Deserialize("Save.bin");
            Array.Copy(LoadMap, map, LoadMap.Length);
        }
        void Serialize(string fileName, MapObject[,] savemap)
        {
            using (FileStream stream = File.Create(fileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, savemap);
            }
        }
        static MapObject[,] Deserialize (string fileName)
        {
            using (FileStream stream = File.OpenRead(fileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (MapObject[,])formatter.Deserialize(stream);
            }
        }
    }
}
