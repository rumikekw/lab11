using System;

namespace rumi
{
    public class InvalidEventException : Exception
    {
        public InvalidEventException(string message) : base(message)
        {
        }
    }
}