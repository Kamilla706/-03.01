using ConsoleApp129;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp129.Tests
{
    /// <summary>
    /// Тесты для класса InventoryService (сервис работы с инвентарём).
    /// Проверяют использование предметов и изменение характеристик игрока.
    /// </summary>
    [TestClass]
    public class InventoryServiceTests
    {
        /// <summary>
        /// Тест проверяет, что использование зелья брони (ArmorPotion) увеличивает броню игрока
        /// и уменьшает количество зелий в инвентаре на 1.
        /// </summary>
        [TestMethod]
        public void UseItem_ArmorPotion_IncreasesArmorAndDecreasesCount()
        {
            // Arrange - готовим данные для теста
            var state = new PlayerState();                    // Создаём состояние игрока
            var service = new InventoryService(state);       // Создаём сервис инвентаря
            var armorPotion = state.Inventory[2];            // Берём зелье брони (3-й предмет)
            int initialArmor = state.PlayerArmor;            // Запоминаем начальную броню
            int initialCount = armorPotion.Count;            // Запоминаем начальное количество зелий

            // Act - вызываем приватный метод UseItem через рефлексию
            var method = typeof(InventoryService).GetMethod("UseItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { armorPotion });

            // Assert - проверяем, что броня увеличилась, а количество зелий уменьшилось
            Assert.AreEqual(initialArmor + armorPotion.Recover, state.PlayerArmor);
            Assert.AreEqual(initialCount - 1, armorPotion.Count);
        }

        /// <summary>
        /// Тест проверяет, что использование зелья здоровья увеличивает здоровье игрока
        /// и уменьшает количество зелий в инвентаре на 1.
        /// </summary>
        [TestMethod]
        public void UseItem_HealthPotion_IncreasesHPAndDecreasesCount()
        {
            // Arrange - готовим данные для теста
            var state = new PlayerState();                    // Создаём состояние игрока
            var service = new InventoryService(state);       // Создаём сервис инвентаря
            var healthPotion = state.Inventory[0];           // Берём зелье здоровья (1-й предмет)
            int initialHP = state.PlayerHP;                  // Запоминаем начальное здоровье
            int initialCount = healthPotion.Count;           // Запоминаем начальное количество зелий

            // Act - вызываем приватный метод UseItem через рефлексию
            var method = typeof(InventoryService).GetMethod("UseItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { healthPotion });

            // Assert - проверяем, что здоровье увеличилось, а количество зелий уменьшилось
            Assert.AreEqual(initialHP + healthPotion.Recover, state.PlayerHP);
            Assert.AreEqual(initialCount - 1, healthPotion.Count);
        }
    }

}
