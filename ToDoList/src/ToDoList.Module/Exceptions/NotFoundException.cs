using System;

namespace TestApp.ToDoList.Module.Exceptions
{
    public sealed class NotFoundException : Exception
    {
        public NotFoundException(string message) : base (message) { }
    }
}
