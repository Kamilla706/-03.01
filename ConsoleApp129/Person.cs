using System;

namespace ConsoleApp129
{
    /// <summary>
    /// отвечает за отображение существ
    /// </summary>
    [Serializable]
    internal class Person : MapObject //Общий класс для персонажей
    {
        int pointX;
        int pointY;
        /// <summary>
        /// инициализирует новый экземпляр класса с указанием координат
        /// </summary>
        /// <param name="X">координата Х</param>
        /// <param name="Y">координата У</param>
        public Person(int X, int Y)
        {
            pointX = X; pointY = Y;
        }
        public override char Rendering_on_the_map()
        {
            return '☺';
        }
    }
    /// <summary>
    /// отображает игрока на карте
    /// </summary>
    [Serializable]
    internal class Hero : Person //класс отрисовки игрока
    {
        /// <summary>
        /// инициализирует новый экземпляр класса с указанием координат
        /// </summary>
        /// <param name="X">координата Х</param>
        /// <param name="Y">координата У</param>
        public Hero(int X, int Y) : base(X, Y)
        {
        }
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            return '☻';
        }
    }
    /// <summary>
    /// отображает врага на карте
    /// </summary>
    [Serializable]
    internal class Enemy : Person //класс отрисовки врага
    {
        /// <summary>
        /// инициализирует новый экземпляр класса с указанием координат
        /// </summary>
        /// <param name="X">координата Х</param>
        /// <param name="Y">координата У</param>
        public Enemy(int X, int Y) : base(X, Y)
        {
        }
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            return base.Rendering_on_the_map();
        }
    }
    /// <summary>
    /// отображает врага на карте
    /// </summary>
    [Serializable]
    internal class Trader : Person //класс отрисовки торговцев
    {
        /// <summary>
        /// инициализирует новый экземпляр класса с указанием координат
        /// </summary>
        /// <param name="X">координата Х</param>
        /// <param name="Y">координата У</param>
        public Trader(int X, int Y) : base(X, Y)
        {
        }
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            return '§';
        }
    }
}