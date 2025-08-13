namespace RealTimePoll.Domain.Exceptions;

public class InvalidOptionException : Exception
{
    public InvalidOptionException(string option)
        : base($"Invalid option: {option}")
    {
    }
}
