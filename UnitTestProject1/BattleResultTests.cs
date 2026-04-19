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
    /// Тесты для перечисления BattleResult (результаты боя).
    /// Проверяют, что перечисление доступно и содержит все необходимые значения.
    /// </summary>
    [TestClass]
    public class BattleResultTests
    {
        /// <summary>
        /// Тест проверяет, что все значения перечисления BattleResult доступны и имеют правильные имена.
        /// </summary>
        [TestMethod]
        public void BattleResult_EnumValues_AreAccessible()
        {
            // Act - получаем значения перечисления
            var defeated = BattleResult.EnemyDefeated;  // Враг побеждён
            var escaped = BattleResult.Escaped;        // Побег
            var died = BattleResult.PlayerDied;        // Игрок погиб

            // Assert - проверяем, что значения соответствуют ожидаемым
            Assert.AreEqual(BattleResult.EnemyDefeated, defeated);
            Assert.AreEqual(BattleResult.Escaped, escaped);
            Assert.AreEqual(BattleResult.PlayerDied, died);
        }
    }
}
