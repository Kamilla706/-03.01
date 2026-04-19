using System;
using System.IO;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для вывода текстовых экранов и служебных сообщений в консоль.
    /// </summary>
    internal static class ConsoleRenderer
    {
        /// <summary>
        /// Выводит содержимое текстового файла в консоль.
        /// </summary>
        /// <param name="filePath">Путь к файлу с экраном.</param>
        public static void RenderFromFile(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }

        /// <summary>
        /// Выводит сообщение и ожидает нажатия клавиши.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        public static void WaitForContinue(string message = "Нажмите любую кнопку для продолжения...")
        {
            Console.Write(message);
            Console.ReadKey();
        }
    }
}
