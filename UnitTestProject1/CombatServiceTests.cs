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
    /// Тесты для класса CombatService (боевая система).
    /// Проверяют создание сервиса и инициализацию врага.
    /// </summary>
    [TestClass]
    public class CombatServiceTests
    {
        /// <summary>
        /// Тест проверяет, что конструктор CombatService работает без ошибок
        /// и создаёт экземпляр класса.
        /// </summary>
        [TestMethod]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange - готовим зависимости для конструктора
            var state = new PlayerState();
            var random = new Random();
            var inventoryService = new InventoryService(state);

            // Act - пытаемся создать экземпляр CombatService
            Exception exception = null;
            try
            {
                var combatService = new CombatService(state, random, inventoryService);
            }
            catch (Exception ex)
            {
                exception = ex;  // Запоминаем исключение, если оно возникло
            }

            // Assert - проверяем, что исключение не возникло
            Assert.IsNull(exception);
        }

        /// <summary>
        /// Тест проверяет, что конструктор правильно сохраняет все переданные зависимости
        /// (состояние игрока, генератор случайных чисел, сервис инвентаря).
        /// </summary>
        [TestMethod]
        public void Constructor_StoresDependencies()
        {
            // Arrange - создаём зависимости
            var state = new PlayerState();
            var random = new Random();
            var inventoryService = new InventoryService(state);
            var combatService = new CombatService(state, random, inventoryService);

            // Act - через рефлексию получаем значения приватных полей
            var stateField = typeof(CombatService).GetField("state",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var randomField = typeof(CombatService).GetField("random",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var inventoryField = typeof(CombatService).GetField("inventoryService",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            // Assert - проверяем, что сохранённые зависимости совпадают с переданными
            Assert.AreSame(state, stateField?.GetValue(combatService));
            Assert.AreSame(random, randomField?.GetValue(combatService));
            Assert.AreSame(inventoryService, inventoryField?.GetValue(combatService));
        }

        /// <summary>
        /// Тест проверяет, что метод InitializeEnemy устанавливает врагу корректные характеристики:
        /// здоровье от 1 до 9, броня от 7 до 20.
        /// </summary>
        [TestMethod]
        public void InitializeEnemy_SetsValidStats()
        {
            // Arrange - готовим сервис боя
            var state = new PlayerState();
            var random = new Random(42);  // Фиксируем seed для предсказуемости
            var inventoryService = new InventoryService(state);
            var combatService = new CombatService(state, random, inventoryService);

            // Act - вызываем приватный метод InitializeEnemy через рефлексию
            var method = typeof(CombatService).GetMethod("InitializeEnemy",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(combatService, null);

            // Assert - проверяем, что характеристики врага в допустимых диапазонах
            Assert.IsTrue(state.EnemyHP >= 1 && state.EnemyHP <= 9,
                $"EnemyHP должно быть от 1 до 9, но было {state.EnemyHP}");
            Assert.IsTrue(state.EnemyArmor >= 7 && state.EnemyArmor <= 20,
                $"EnemyArmor должно быть от 7 до 20, но было {state.EnemyArmor}");
        }
    }
}
