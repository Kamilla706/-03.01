namespace ConsoleApp129
{
    public class Potion
    {
        public string Color { get; set; } //цвет зелья
        public int Value { get; set; } //повышение здоровья на это число

        public Potion (string color)
        {
            Color = color;
            Value = 0;
        }
    }

    public class RedPotion : Potion
    {
        public RedPotion() : base("Red")
        {
            Value = 10;
        }
    }

    public class BluePotion : Potion
    {
        public BluePotion() : base("Blue")
        {
            Value = 20;
        }
    }
}
