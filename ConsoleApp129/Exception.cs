using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс исключений при неверном вводе пользователя.
    /// </summary>
    internal class GameInputException : Exception
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса с сообщением.
        /// </summary>
        /// <param name="message">Текст ошибки.</param>
        public GameInputException(string message)
            : base(message)
        {
        }
    }

    /// <summary>
    /// Класс поиска исключений в настройках программы.
    /// </summary>
    internal class OptionsException : Exception
    {
        public int Code { get; }

        /// <summary>
        /// Инициализирует новый экземпляр класса с сообщением.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        public OptionsException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с сообщением об ошибке.
        /// </summary>
        public OptionsException()
            : base("Произошла ошибка")
        {
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с сообщением и кодом ошибки.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <param name="code">Код ошибки.</param>
        public OptionsException(string message, int code)
            : base(message)
        {
            Code = code;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса с сообщением и вложенным исключением.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        /// <param name="inner">Вложенное исключение.</param>
        public OptionsException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Метод для вывода ошибки пользователю.
        /// </summary>
        /// <returns>Сообщение для пользователя и стек трассировки.</returns>
        public override string ToString()
        {
            string trace = InnerException != null ? InnerException.StackTrace : StackTrace;
            return $"Ошибка: {Message}\nСтек трассировки:\n{trace}";
        }
    }
}
