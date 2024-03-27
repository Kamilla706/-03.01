namespace ConsoleApp129
{
    /// <summary>
    /// класс основной программы
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// инициализация объекта класса и запуск метода главного меню игры 
        /// </summary>
        /// <param name="args">Массив строк, который передаётся в приложение при его запуске</param>
        static void Main(string[] args)
        {
            MainMenu Game = new MainMenu(); //Объект класса главного меню
            Game.StartMenu(); //запуск игры
        }
    }
}