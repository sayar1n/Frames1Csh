namespace Frames1.Exceptions;

public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}