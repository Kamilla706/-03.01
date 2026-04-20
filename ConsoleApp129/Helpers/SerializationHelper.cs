using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для сериализации игровых объектов.
    /// </summary>
    public class SerializationHelper
    {
        /// <summary>
        /// Метод для сериализации игровых объектов.
        /// </summary>
        /// <typeparam name="T">int, string.</typeparam>
        /// <param name="obj">Игровые объекты для сохранения.</param>
        /// <param name="filename">Название файла сохранения.</param>
        public static void SerializeObject<T>(T obj, string filename) // сохранение в файл
        {
            IFormatter formatter = new BinaryFormatter();
            using (Stream stream = new FileStream(filename, FileMode.Create, FileAccess.Write))
            {
                formatter.Serialize(stream, obj);
            }
        }

        /// <summary>
        /// Метод для десериализации потока данных из файла в игровые объекты.
        /// </summary>
        /// <typeparam name="T">int, string.</typeparam>
        /// <param name="filename">Название файла сохранения.</param>
        /// <returns></returns>
        public static T DeserializeObject<T>(string filename) // загрузка из файла
        {
            IFormatter formatter = new BinaryFormatter();
            using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                return (T)formatter.Deserialize(stream);
            }
        }
    }
}