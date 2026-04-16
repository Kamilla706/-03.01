using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс используется для хранения сохранённых переменных и дальнейшей загрузки их в программу.
    /// </summary>
    [Serializable]
    public class SavesObject
    {
        public int S_Player_HP { get; set; }

        public int S_Enemy_HP { get; set; }

        public int S_Enemy_Armor { get; set; }

        public int S_Player_Armor { get; set; }

        public int S_Coins { get; set; }

        public int BlueHealthPotionCount { get; set; }

        public int RedHealthPotionCount { get; set; }

        public int ArmorPotionCount { get; set; }
    }

    /// <summary>
    /// Класс используется для хранения параметров объектов инвентаря.
    /// </summary>
    [Serializable]
    internal class InventoryObjects
    {
        public string Name { get; set; }

        public int Recover { get; set; }

        public int Count { get; set; }

        public int Cost { get; set; }

        /// <summary>
        /// Вывод основной информации.
        /// </summary>
        /// <returns>Имя и количество предмета.</returns>
        public string Inventory_Object()
        {
            return $"{Name}: {Count}";
        }
    }

    /// <summary>
    /// Класс хранит текущее состояние игрока.
    /// </summary>
    [Serializable]
    internal class PlayerState
    {
        public int PlayerHP { get; set; } = 5;

        public int EnemyHP { get; set; }

        public int EnemyArmor { get; set; }

        public int PlayerArmor { get; set; } = 7;

        public int Coins { get; set; } = 3;

        public List<InventoryObjects> Inventory { get; } = new List<InventoryObjects>()
        {
            new InventoryObjects() { Name = "BlueHealthPotion", Recover = 10, Count = 1, Cost = 3 },
            new InventoryObjects() { Name = "RedHealthPotion", Recover = 15, Count = 1, Cost = 5 },
            new InventoryObjects() { Name = "ArmorPotion", Recover = 2, Count = 2, Cost = 2 },
        };
    }

    /// <summary>
    /// Класс игрока координирует работу игровых сервисов.
    /// </summary>
    internal class Player
    {
        static Player currentPlayer;

        readonly Random random = new Random();
        readonly PlayerState state;
        readonly InventoryService inventoryService;
        readonly TradeService tradeService;
        readonly CombatService combatService;

        /// <summary>
        /// Инициализирует новый экземпляр класса игрока.
        /// </summary>
        public Player()
        {
            state = new PlayerState();
            inventoryService = new InventoryService(state);
            tradeService = new TradeService(state);
            combatService = new CombatService(state, random, inventoryService);
            currentPlayer = this;
        }

        /// <summary>
        /// Запускает меню боя с врагом.
        /// </summary>
        /// <returns>Результат завершения боя.</returns>
        public BattleResult PlayerMenu()
        {
            BattleResult battleResult = combatService.StartBattle();
            if (battleResult == BattleResult.PlayerDied)
            {
                Player_Die();
            }

            return battleResult;
        }

        /// <summary>
        /// Открывает инвентарь игрока.
        /// </summary>
        public void Player_Inventory()
        {
            inventoryService.ShowInventory();
        }

        /// <summary>
        /// Открывает меню торговли.
        /// </summary>
        public void Trader_Menu()
        {
            tradeService.ShowMenu();
        }

        /// <summary>
        /// Запускается в случае смерти игрока и заканчивает игру.
        /// </summary>
        void Player_Die()
        {
            Console.Clear();
            Process.Start(new ProcessStartInfo(@"Die.jpg") { UseShellExecute = true });
            Environment.Exit(0);
        }

        /// <summary>
        /// Сохраняет состояние текущего игрока.
        /// </summary>
        /// <returns>Объект с данными игрока.</returns>
        public static SavesObject SaveObjects()
        {
            if (currentPlayer == null)
            {
                return new SavesObject();
            }

            return currentPlayer.CreateSaveObject();
        }

        /// <summary>
        /// Загружает состояние игрока из сохранения.
        /// </summary>
        /// <param name="newObjects">Сохранённые данные игрока.</param>
        public static void LoadObjects(SavesObject newObjects)
        {
            if (currentPlayer == null)
            {
                currentPlayer = new Player();
            }

            currentPlayer.ApplySaveObject(newObjects);
        }

        /// <summary>
        /// Формирует объект сохранения на основе текущего состояния.
        /// </summary>
        /// <returns>Объект сохранения.</returns>
        SavesObject CreateSaveObject()
        {
            return new SavesObject()
            {
                S_Player_HP = state.PlayerHP,
                S_Enemy_HP = state.EnemyHP,
                S_Player_Armor = state.PlayerArmor,
                S_Enemy_Armor = state.EnemyArmor,
                S_Coins = state.Coins,
                BlueHealthPotionCount = state.Inventory[0].Count,
                RedHealthPotionCount = state.Inventory[1].Count,
                ArmorPotionCount = state.Inventory[2].Count,
            };
        }

        /// <summary>
        /// Применяет загруженные данные к текущему игроку.
        /// </summary>
        /// <param name="newObjects">Сохранённые данные.</param>
        void ApplySaveObject(SavesObject newObjects)
        {
            state.PlayerHP = newObjects.S_Player_HP;
            state.EnemyHP = newObjects.S_Enemy_HP;
            state.PlayerArmor = newObjects.S_Player_Armor;
            state.EnemyArmor = newObjects.S_Enemy_Armor;
            state.Coins = newObjects.S_Coins;
            state.Inventory[0].Count = newObjects.BlueHealthPotionCount;
            state.Inventory[1].Count = newObjects.RedHealthPotionCount;
            state.Inventory[2].Count = newObjects.ArmorPotionCount;
        }
    }
}
