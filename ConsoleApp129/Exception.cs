using System;

namespace ConsoleApp129
{
    /// <summary>
    /// Класс поиска исключений в настройках программы
    /// </summary>
    internal class OptionsException : Exception
    {
        public int Code { get; } //Код ошибки
        /// <summary>
        /// инициализирует новый экземпляр класса с сообщением
        /// </summary>
        /// <param name="message">сообщение для пользователя</param>
        public OptionsException (string message) : base(message) //конструкторы для ошибок
        {
        }
        /// <summary>
        /// инициализирует новый экземпляр класса с сообщением об ошибке
        /// </summary>
        public OptionsException () : base ("Произошла ошибка")
        {
        }
        /// <summary>
        /// инициализирует новый экземпляр класса с сообщением и кодом ошибки.
        /// </summary>
        /// <param name="message">сообщение для пользователя</param>
        /// <param name="code">код ошибки</param>
        public OptionsException (string message, int code) : base (message)
        {
            Code = code; //код ошибки
        }
        /// <summary>
        /// инициализирует новый экземпляр класса с сообщением и выводом исключения
        /// </summary>
        /// <param name="message">сообщение для пользователя</param>
        /// <param name="inner">исключение</param>
        public OptionsException(string message, Exception inner)
        : base(message, inner) { }

        /// <summary>
        /// метод для вывода ошибки пользователю
        /// </summary>
        /// <returns>Сообщение для пользователя и стек трассировки</returns>
        public override string ToString() 
        {
            return $"Ошибка: {Message}\n" +
           $"Стек трассировки:\n{StackTrace}";
        }
    }
}
