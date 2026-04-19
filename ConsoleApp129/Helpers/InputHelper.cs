using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс для безопасного чтения числового ввода пользователя.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>
        /// Считывает целое число в заданном диапазоне.
        /// </summary>
        /// <param name="prompt">Подсказка для пользователя.</param>
        /// <param name="minValue">Минимально допустимое значение.</param>
        /// <param name="maxValue">Максимально допустимое значение.</param>
        /// <returns>Корректное число из диапазона.</returns>
        public static int ReadIntInRange(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                try
                {
                    return ParseIntInRange(input, minValue, maxValue);
                }
                catch (GameInputException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
        }

        /// <summary>
        /// Проверяет корректность введённого числа.
        /// </summary>
        /// <param name="input">Строка, введённая пользователем.</param>
        /// <param name="minValue">Минимально допустимое значение.</param>
        /// <param name="maxValue">Максимально допустимое значение.</param>
        /// <returns>Число в заданном диапазоне.</returns>
        public static int ParseIntInRange(string input, int minValue, int maxValue)
        {
            if (!int.TryParse(input, out int value))
            {
                throw new GameInputException("Ошибка: необходимо ввести целое число.");
            }

            if (value < minValue || value > maxValue)
            {
                throw new GameInputException($"Ошибка: введите число от {minValue} до {maxValue}.");
            }

            return value;
        }
    }
}
