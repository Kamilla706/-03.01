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
    /// Тесты для класса TradeService (сервис торговли).
    /// Проверяют покупку предметов у торговца.
    /// </summary>
    [TestClass]
    public class TradeServiceTests
    {
        /// <summary>
        /// Тест проверяет, что при достаточном количестве монет предмет успешно покупается:
        /// количество монет уменьшается на стоимость, количество предмета увеличивается на 1.
        /// </summary>
        [TestMethod]
        public void BuyItem_SufficientCoins_ItemAddedAndCoinsDecreased()
        {
            // Arrange - готовим данные для теста
            var state = new PlayerState();              // Создаём состояние игрока
            var service = new TradeService(state);     // Создаём сервис торговли
            var item = state.Inventory[0];              // Берём первый предмет
            int initialCoins = state.Coins;            // Запоминаем начальное количество монет
            int initialCount = item.Count;             // Запоминаем начальное количество предмета

            // Act - вызываем приватный метод BuyItem через рефлексию
            var method = typeof(TradeService).GetMethod("BuyItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { item });

            // Assert - проверяем, что монеты уменьшились, а предметов стало больше
            Assert.AreEqual(initialCoins - item.Cost, state.Coins);
            Assert.AreEqual(initialCount + 1, item.Count);
        }

        /// <summary>
        /// Тест проверяет, что при недостатке монет покупка не происходит:
        /// количество монет и количество предмета остаются неизменными.
        /// </summary>
        [TestMethod]
        public void BuyItem_InsufficientCoins_NoChanges()
        {
            // Arrange - готовим данные для теста
            var state = new PlayerState();              // Создаём состояние игрока
            var service = new TradeService(state);     // Создаём сервис торговли
            var item = state.Inventory[0];              // Берём первый предмет
            state.Coins = 0;                           // Устанавливаем 0 монет (недостаточно)
            int initialCoins = state.Coins;            // Запоминаем начальное количество монет
            int initialCount = item.Count;             // Запоминаем начальное количество предмета

            // Act - вызываем приватный метод BuyItem через рефлексию
            var method = typeof(TradeService).GetMethod("BuyItem",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(service, new object[] { item });

            // Assert - проверяем, что ничего не изменилось
            Assert.AreEqual(initialCoins, state.Coins);
            Assert.AreEqual(initialCount, item.Count);
        }
    }
}
