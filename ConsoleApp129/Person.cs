using System;

namespace ConsoleApp129
{
    internal class Player
    {
        public int HP = 5;
        int Money = 100;

        public void Menu()
        {
            Console.Write("Монеты: ");
            Console.WriteLine(Money);
            Console.WriteLine("1. Купить ХП(5) \n2. Купить бессмертие(120)");
        }
        public void Die()
        {
            Console.Clear();
            Console.WriteLine("You died, press any button.");
            Console.ReadLine();
            Environment.Exit(0);
        }
    }

    internal class Person : MapObject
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

    internal class Hero : Person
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

    internal class Enemy : Person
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
