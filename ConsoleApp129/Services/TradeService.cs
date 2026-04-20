using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для торговли с торговцем.
    /// </summary>
    public class TradeService
    {
        readonly PlayerState state;

        /// <summary>
        /// Initializes a new instance of the <see cref="TradeService"/> class.
        /// Инициализирует новый экземпляр класса торговли.
        /// </summary>
        /// <param name="state">Текущее состояние игрока.</param>
        public TradeService(PlayerState state)
        {
            this.state = state;
        }

        /// <summary>
        /// Отображает меню торговли.
        /// </summary>
        public void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleRenderer.RenderFromFile("Trader.txt");
                Console.SetCursorPosition(0, 23);
                Console.Write($"У вас {this.state.Coins} монет.");
                Console.SetCursorPosition(0, 24);

                for (int i = 0; i < this.state.Inventory.Count; i++)
                {
                    InventoryObjects item = this.state.Inventory[i];
                    Console.WriteLine($"{i + 1}.{item.Name}. Восстановление: {item.Recover}. Стоимость: {item.Cost}.");
                }

                int exitOption = this.state.Inventory.Count + 1;
                Console.WriteLine($"{exitOption}.Выход");
                int choice = InputHelper.ReadIntInRange("Выберите предмет для покупки: ", 1, exitOption);

                if (choice == exitOption)
                {
                    return;
                }

                this.BuyItem(this.state.Inventory[choice - 1]);
                ConsoleRenderer.WaitForContinue(" Нажмите для продолжения...");
                Console.Clear();
            }
        }

        /// <summary>
        /// Выполняет покупку предмета.
        /// </summary>
        /// <param name="item">Предмет для покупки.</param>
        void BuyItem(InventoryObjects item)
        {
            if (item.Cost <= this.state.Coins)
            {
                item.Count += 1;
                this.state.Coins -= item.Cost;
                Console.Write($"Предмет {item.Name} добавлен в инвентарь.");
            }
            else
            {
                Console.Write("Недостаточно средств.");
            }
        }
    }
}
