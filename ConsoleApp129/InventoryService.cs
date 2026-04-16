using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для работы с инвентарём игрока.
    /// </summary>
    internal class InventoryService
    {
        readonly PlayerState state;

        /// <summary>
        /// Инициализирует новый экземпляр класса для работы с инвентарём.
        /// </summary>
        /// <param name="state">Текущее состояние игрока.</param>
        public InventoryService(PlayerState state)
        {
            this.state = state;
        }

        /// <summary>
        /// Отображает инвентарь и позволяет использовать предмет.
        /// </summary>
        public void ShowInventory()
        {
            Console.Clear();
            ConsoleRenderer.RenderFromFile("Inventory.txt");
            Console.SetCursorPosition(0, 23);
            Console.WriteLine($"У вас: Здоровье {state.PlayerHP}, броня {state.PlayerArmor}, деньги: {state.Coins}\n");

            List<InventoryObjects> availableItems = state.Inventory.Where(item => item.Count > 0).ToList();
            if (availableItems.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст.");
                ConsoleRenderer.WaitForContinue();
                Console.Clear();
                return;
            }

            for (int i = 0; i < availableItems.Count; i++)
            {
                Console.WriteLine($"{i + 1}.{availableItems[i].Name}. У вас {availableItems[i].Count}");
            }

            int exitOption = availableItems.Count + 1;
            Console.WriteLine($"{exitOption}.Выход\n");
            int choice = InputHelper.ReadIntInRange("Выберите предмет для использования: ", 1, exitOption);

            if (choice != exitOption)
            {
                UseItem(availableItems[choice - 1]);
            }

            ConsoleRenderer.WaitForContinue("Нажмите для продолжения...");
            Console.Clear();
        }

        /// <summary>
        /// Применяет выбранный предмет.
        /// </summary>
        /// <param name="item">Предмет из инвентаря.</param>
        void UseItem(InventoryObjects item)
        {
            if (item.Name == "ArmorPotion")
            {
                state.PlayerArmor += item.Recover;
                Console.WriteLine($"Вы выпили зелье брони. Класс брони увеличен на {item.Recover}.");
            }
            else
            {
                state.PlayerHP += item.Recover;
                Console.WriteLine($"Вы выпили зелье здоровья. Здоровье увеличено на {item.Recover}.");
            }

            item.Count -= 1;
        }
    }
}
