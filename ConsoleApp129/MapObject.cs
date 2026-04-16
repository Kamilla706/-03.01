using System;

namespace ConsoleApp129
{
    /// <summary>
    /// класс игровых объектов
    /// </summary>
    [Serializable]
    internal abstract class MapObject //классы объектов возможных на карте
    {
        /// <summary>
        /// отображает объект на карте
        /// </summary>
        /// <returns>символ для отображения объекта на карте</returns>
        public abstract char Rendering_on_the_map();
    }
    /// <summary>
    /// класс стены
    /// </summary>
    [Serializable]
    internal class Wall : MapObject
    {
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            return '+';
        }
    }
    /// <summary>
    /// класс игрового поля
    /// </summary>
    [Serializable]
    internal class Field : MapObject
    {
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            return '.';
        }
    }
    /// <summary>
    /// класс деревьев
    /// </summary>
    [Serializable]
    internal class Tree : MapObject
    {
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            return 'T';
        }
    }
}
