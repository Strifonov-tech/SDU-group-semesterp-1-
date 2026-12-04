using System;

namespace ResQFlow
{
    public class InvalidOperatorException : Exception
    {
        public InvalidOperatorException(string message) : base(message)
        {
        }
    }
}