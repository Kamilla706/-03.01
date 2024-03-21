using System;

namespace ConsoleApp129
{
    internal class OptionsException : Exception
    {
        public int Code { get; } //Код ошибки

        public OptionsException (string message) : base(message) //конструкторы для ошибок
        {
        }
        public OptionsException () : base ("Произошла ошибка")
        {
        }
        public OptionsException (string message, int code) : base (message)
        {
            Code = code; //код ошибки
        }
        public OptionsException(string message, Exception inner)
        : base(message, inner) { }

        public override string ToString() //метод вывода текста исключения
        {
            return $"Ошибка: {Message}\n" +
           $"Стек трассировки:\n{StackTrace}";
        }
    }
}
