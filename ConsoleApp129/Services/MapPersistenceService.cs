using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для сохранения и загрузки карты и данных игрока.
    /// </summary>
    internal class MapPersistenceService
    {
        /// <summary>
        /// Сохраняет карту и состояние игрока в файлы.
        /// </summary>
        /// <param name="mapFileName">Имя файла карты.</param>
        /// <param name="objectsFileName">Имя файла данных игрока.</param>
        /// <param name="map">Карта для сохранения.</param>
        /// <param name="saveObject">Состояние игрока.</param>
        public void SaveGame(string mapFileName, string objectsFileName, MapObject[,] map, SavesObject saveObject)
        {
            SerializeMap(mapFileName, map);
            SerializationHelper.SerializeObject(saveObject, objectsFileName);
        }

        /// <summary>
        /// Загружает карту из файла.
        /// </summary>
        /// <param name="mapFileName">Имя файла карты.</param>
        /// <returns>Загруженная карта.</returns>
        public MapObject[,] LoadMap(string mapFileName)
        {
            using (FileStream stream = File.OpenRead(mapFileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (MapObject[,])formatter.Deserialize(stream);
            }
        }

        /// <summary>
        /// Загружает состояние игрока из файла.
        /// </summary>
        /// <param name="objectsFileName">Имя файла данных игрока.</param>
        /// <returns>Сохранённые данные игрока.</returns>
        public SavesObject LoadPlayerState(string objectsFileName)
        {
            return SerializationHelper.DeserializeObject<SavesObject>(objectsFileName);
        }

        /// <summary>
        /// Сериализует карту в файл.
        /// </summary>
        /// <param name="fileName">Имя файла сохранения.</param>
        /// <param name="map">Карта для сохранения.</param>
        static void SerializeMap(string fileName, MapObject[,] map)
        {
            using (FileStream stream = File.Create(fileName))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, map);
            }
        }
    }
}
