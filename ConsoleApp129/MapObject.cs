using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс используется для отображения объектов на карте
    /// </summary>
    [Serializable]
    internal abstract class MapObject //классы объектов возможных на карте
    {
        /// <summary>
        /// отображает объект на карте
        /// </summary>
        /// <returns>отображает объект на карте</returns>
        public abstract char Rendering_on_the_map();
    }
    /// <summary>
    /// отвечает за отображение стен на карте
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
    /// отвечает за отображение полей на карте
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
    /// отвечает за отображение деревьев на карте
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
