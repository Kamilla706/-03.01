using ConsoleApp129;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp129.Tests
{
    /// <summary>
    /// Тесты для сериализации (сохранение и загрузка игры).
    /// Проверяют сохранение объектов в файл и загрузку из файла.
    /// </summary>
    [TestClass]
    public class SerializationTests
    {
        private const string TestFile = "test_serialization.bin";

        /// <summary>
        /// Тест проверяет, что объект правильно сериализуется в файл и десериализуется обратно
        /// без потери данных. Проверяются здоровье, монеты и количество зелий.
        /// </summary>
        [TestMethod]
        public void SerializeDeserialize_RoundTrip_ObjectsEqual()
        {
            // Arrange - создаём тестовый объект
            var original = new SavesObject
            {
                S_Player_HP = 10,
                S_Coins = 99,
                BlueHealthPotionCount = 5
            };

            // Act - сохраняем объект в файл, затем загружаем обратно
            SerializationHelper.SerializeObject(original, TestFile);
            var deserialized = SerializationHelper.DeserializeObject<SavesObject>(TestFile);

            // Assert - проверяем, что загруженный объект совпадает с исходным
            Assert.AreEqual(original.S_Player_HP, deserialized.S_Player_HP);
            Assert.AreEqual(original.S_Coins, deserialized.S_Coins);
            Assert.AreEqual(original.BlueHealthPotionCount, deserialized.BlueHealthPotionCount);

            // Cleanup - удаляем временный файл
            if (File.Exists(TestFile))
            {
                File.Delete(TestFile);
            }
        }

        /// <summary>
        /// Тест проверяет, что при попытке загрузить несуществующий файл
        /// выбрасывается исключение FileNotFoundException.
        /// </summary>
        [TestMethod]
        public void DeserializeObject_FileNotFound_ThrowsException()
        {
            // Act & Assert - проверяем, что возникает исключение FileNotFoundException
            bool exceptionThrown = false;
            try
            {
                SerializationHelper.DeserializeObject<SavesObject>("nonexistent_file_12345.bin");
            }
            catch (FileNotFoundException)
            {
                exceptionThrown = true;  // Исключение перехвачено - тест пройден
            }
            Assert.IsTrue(exceptionThrown, "Ожидалось FileNotFoundException");
        }
    }
}
