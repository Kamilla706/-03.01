using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp129.Tests
{
    /// <summary>
    /// Тесты для класса PlayerState (состояние игрока).
    /// Проверяют начальные значения характеристик игрока при создании нового объекта.
    /// </summary>
    [TestClass]
    public class PlayerStateTests
    {
        /// <summary>
        /// Тест проверяет, что начальное здоровье игрока (PlayerHP) равно 5.
        /// </summary>
        [TestMethod]
        public void PlayerState_DefaultHP_ShouldBe5()
        {
            // Arrange - создаём новый объект состояния игрока
            var state = new PlayerState();

            // Assert - проверяем, что здоровье равно 5
            Assert.AreEqual(5, state.PlayerHP);
        }

        /// <summary>
        /// Тест проверяет, что начальная броня игрока (PlayerArmor) равна 7.
        /// </summary>
        [TestMethod]
        public void PlayerState_DefaultArmor_ShouldBe7()
        {
            // Arrange - создаём новый объект состояния игрока
            var state = new PlayerState();

            // Assert - проверяем, что броня равна 7
            Assert.AreEqual(7, state.PlayerArmor);
        }

        /// <summary>
        /// Тест проверяет, что начальное количество монет (Coins) равно 3.
        /// </summary>
        [TestMethod]
        public void PlayerState_DefaultCoins_ShouldBe3()
        {
            // Arrange - создаём новый объект состояния игрока
            var state = new PlayerState();

            // Assert - проверяем, что монет 3
            Assert.AreEqual(3, state.Coins);
        }

        /// <summary>
        /// Тест проверяет, что инвентарь не пустой и содержит 3 предмета.
        /// </summary>
        [TestMethod]
        public void PlayerState_Inventory_ShouldHave3Items()
        {
            // Arrange - создаём новый объект состояния игрока
            var state = new PlayerState();

            // Assert - проверяем, что инвентарь существует и в нём 3 предмета
            Assert.IsNotNull(state.Inventory);
            Assert.AreEqual(3, state.Inventory.Count);
        }
    }
}