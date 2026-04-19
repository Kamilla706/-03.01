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
    /// Тесты для класса InputHelper (вспомогательный класс для ввода данных).
    /// Проверяют корректность парсинга чисел и обработку ошибок ввода.
    /// </summary>
    [TestClass]
    public class InputHelperTests
    {
        /// <summary>
        /// Тест проверяет, что метод ParseIntInRange правильно преобразует строку "5" в число 5,
        /// когда число находится в допустимом диапазоне от 1 до 10.
        /// </summary>
        [TestMethod]
        public void ParseIntInRange_ValidInput_ReturnsValue()
        {
            // Act - вызываем метод с корректными данными
            int result = InputHelper.ParseIntInRange("5", 1, 10);

            // Assert - проверяем, что результат равен 5
            Assert.AreEqual(5, result);
        }

        /// <summary>
        /// Тест проверяет, что при вводе строки "abc" (не число) выбрасывается исключение GameInputException.
        /// </summary>
        [TestMethod]
        public void ParseIntInRange_InvalidInput_ThrowsGameInputException()
        {
            // Act & Assert - проверяем, что при вводе текста вместо числа возникает исключение
            bool exceptionThrown = false;
            try
            {
                InputHelper.ParseIntInRange("abc", 1, 10);
            }
            catch (GameInputException)
            {
                exceptionThrown = true;  // Исключение перехвачено - тест пройден
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось исключение GameInputException");
        }

        /// <summary>
        /// Тест проверяет, что при вводе числа 20 (выходит за пределы диапазона 1-10)
        /// выбрасывается исключение GameInputException.
        /// </summary>
        [TestMethod]
        public void ParseIntInRange_OutOfRange_ThrowsGameInputException()
        {
            // Act & Assert - проверяем, что при вводе числа вне диапазона возникает исключение
            bool exceptionThrown = false;
            try
            {
                InputHelper.ParseIntInRange("20", 1, 10);
            }
            catch (GameInputException)
            {
                exceptionThrown = true;  // Исключение перехвачено - тест пройден
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось исключение GameInputException");
        }
    }
}
