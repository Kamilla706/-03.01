using System;
using System.IO;

namespace ConsoleApp129
{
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