using System;

namespace TestApp.ToDoList.Module.Exceptions
{
    public sealed class ValidationException : Exception
    {
        public ValidationException(string message) : base (message) { }
    }
}