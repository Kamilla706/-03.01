using System;

namespace ConsoleApp129
{
    [Serializable]
    internal abstract class MapObject //классы объектов возможных на карте
    {
        public abstract char Rendering_on_the_map();
    }
    [Serializable]
    internal class Wall : MapObject
    {       
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            return '+';
        }
    }
    [Serializable]
    internal class Field : MapObject
    {
        public override char Rendering_on_the_map()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            return '.';
        }
    }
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
