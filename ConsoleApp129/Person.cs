using System;
using System.IO;

namespace ConsoleApp129
{
    internal class Player //класс игрока
    {
        int HP = 5;
        //int Enemy_HP = 5;
        //int Attack = 3;
        //int Enemy_attack = 4;

        public void PlayerMenu() //меню сражения с врагами
        {
            int CheckMenu = 1;
            while (true)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"Здоровье игрока: {HP}");
                ConsoleKey key3;
                MenuRender(CheckMenu); // отрисовка меню
                switch (key3 = Console.ReadKey().Key)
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
                            case 3:
                                Console.Clear();
                                return;                                                                
                        }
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
        void MenuRender(int CheckMenu)
        {
            string filePath = "Attack.txt";
            switch (CheckMenu)
            {
                case 1:
                    filePath = "Attack.txt";
                    break;
                case 2:
                    filePath = "Peac.txt";
                    break;
                case 3:
                    filePath = "Away.txt";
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
        void Die() //метод смерти игрока
        {
            Console.Clear();
            Console.WriteLine("You died, press any button.");
            Console.ReadKey();
            Environment.Exit(0);
        }
    }
    [Serializable]
    internal class Person : MapObject //Общий класс для персонажей
    {
        int pointX;
        int pointY;

        public Person(int X,int Y)
        {
            pointX = X; pointY = Y; 
        }
        public override char Rendering_on_the_map()
        {
            return '☺';
        }
    }
    [Serializable]
    internal class Hero : Person //класс отрисовки игрока
    {
        public Hero(int X, int Y) : base(X, Y)
        {
        }
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            return '☻';
        }
    }
    [Serializable]
    internal class Enemy : Person //класс отрисовки врага
    {
        public Enemy(int X, int Y) : base(X, Y)
        {
        }
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            return base.Rendering_on_the_map();
        }
    }
}