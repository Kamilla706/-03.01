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
    /// Тесты для класса Options (настройки игры).
    /// Проверяют значения шансов генерации объектов на карте.
    /// </summary>
    [TestClass]
    public class OptionsTests
    {
        /// <summary>
        /// Тест проверяет, что значения шансов по умолчанию корректны:
        /// стены - 12%, враги - 15%, деревья - 20%.
        /// </summary>
        [TestMethod]
        public void Opchens_ReturnsCorrectDefaultValues()
        {
            // Act - получаем кортеж со значениями шансов
            var (wall, enemy, tree) = Options.Opchens();

            // Assert - проверяем, что значения соответствуют ожидаемым
            Assert.AreEqual(12, wall);   // Шанс спавна стен
            Assert.AreEqual(15, enemy);  // Шанс спавна врагов
            Assert.AreEqual(20, tree);   // Шанс спавна деревьев
        }

        /// <summary>
        /// Тест проверяет, что при попытке установить сумму шансов больше 100%
        /// выбрасывается исключение OptionsException.
        /// </summary>
        [TestMethod]
        public void CalcChance_ExceedsLimit_ThrowsOptionsException()
        {
            // Arrange - значения, сумма которых превышает 100 (80+30=110)
            int value = 0;
            int value1 = 80;
            int value2 = 30;

            // Act & Assert - проверяем, что возникает исключение
            bool exceptionThrown = false;
            try
            {
                var method = typeof(Options).GetMethod("Calc_Chance",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
                method?.Invoke(null, new object[] { value, value1, value2 });
            }
            catch (Exception ex) when (ex.InnerException is OptionsException)
            {
                exceptionThrown = true;  // Исключение перехвачено - тест пройден
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось OptionsException");
        }
    }
}
