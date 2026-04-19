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
    /// Тесты для класса Player (игрок).
    /// Проверяют создание игрока, сохранение и загрузку состояния.
    /// </summary>
    [TestClass]
    public class PlayerTests
    {
        /// <summary>
        /// Тест проверяет, что конструктор Player работает без ошибок.
        /// </summary>
        [TestMethod]
        public void Constructor_DoesNotThrowException()
        {
            // Act - пытаемся создать экземпляр игрока
            Exception exception = null;
            try
            {
                var player = new Player();
            }
            catch (Exception ex)
            {
                exception = ex;  // Запоминаем исключение, если оно возникло
            }

            // Assert - проверяем, что исключение не возникло
            Assert.IsNull(exception);
        }

        /// <summary>
        /// Тест проверяет, что метод сохранения состояния игрока работает без ошибок.
        /// </summary>
        [TestMethod]
        public void SaveObjects_DoesNotThrowException()
        {
            // Act - пытаемся сохранить состояние игрока
            Exception exception = null;
            try
            {
                var result = Player.SaveObjects();
            }
            catch (Exception ex)
            {
                exception = ex;  // Запоминаем исключение, если оно возникло
            }

            // Assert - проверяем, что исключение не возникло
            Assert.IsNull(exception);
        }

        /// <summary>
        /// Тест проверяет, что сохранение и последующая загрузка состояния игрока
        /// корректно восстанавливают все данные (здоровье, монеты и т.д.).
        /// </summary>
        [TestMethod]
        public void SaveAndLoadObjects_PreservesData()
        {
            // Arrange - создаём игрока и сохраняем его состояние
            var player = new Player();
            var savedObject = Player.SaveObjects();

            // Модифицируем сохранённые данные
            savedObject.S_Player_HP = 100;
            savedObject.S_Coins = 999;

            // Act - загружаем изменённые данные и снова сохраняем
            Player.LoadObjects(savedObject);
            var newSavedObject = Player.SaveObjects();

            // Assert - проверяем, что данные сохранились корректно
            Assert.AreEqual(100, newSavedObject.S_Player_HP);
            Assert.AreEqual(999, newSavedObject.S_Coins);
        }
    }

}
