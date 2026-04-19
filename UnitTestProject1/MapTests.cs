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
    /// Тесты для класса Map (игровая карта).
    /// Проверяют генерацию карты, её размеры и размещение героя.
    /// </summary>
    [TestClass]
    public class MapTests
    {
        /// <summary>
        /// Тест проверяет, что метод генерации карты работает без ошибок.
        /// </summary>
        [TestMethod]
        public void MapGeneration_DoesNotThrowException()
        {
            // Arrange - создаём новую карту
            var map = new Map();

            // Act - пытаемся сгенерировать карту
            Exception exception = null;
            try
            {
                map.Map_generation();
            }
            catch (Exception ex)
            {
                exception = ex;  // Запоминаем исключение, если оно возникло
            }

            // Assert - проверяем, что исключение не возникло
            Assert.IsNull(exception);
        }

        /// <summary>
        /// Тест проверяет, что сгенерированная карта имеет правильный размер 25x25.
        /// </summary>
        [TestMethod]
        public void MapGeneration_CreatesCorrectSize()
        {
            // Arrange - создаём и генерируем карту
            var map = new Map();
            map.Map_generation();

            // Act - через рефлексию получаем массив карты
            var mapField = typeof(Map).GetField("map",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var generatedMap = mapField?.GetValue(map) as MapObject[,];

            // Assert - проверяем размеры карты (25 строк, 25 столбцов)
            Assert.IsNotNull(generatedMap);
            Assert.AreEqual(25, generatedMap?.GetLength(0));
            Assert.AreEqual(25, generatedMap?.GetLength(1));
        }

        /// <summary>
        /// Тест проверяет, что герой (Hero) всегда находится в центре карты
        /// с координатами (12, 12) при размере карты 25x25.
        /// </summary>
        [TestMethod]
        public void MapGeneration_HeroInCenter()
        {
            // Arrange - создаём и генерируем карту
            var map = new Map();
            map.Map_generation();

            // Act - через рефлексию получаем массив карты
            var mapField = typeof(Map).GetField("map",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var generatedMap = mapField?.GetValue(map) as MapObject[,];

            // Assert - проверяем, что в центре карты находится герой
            Assert.IsInstanceOfType(generatedMap?[12, 12], typeof(Hero));
        }
    }
}
