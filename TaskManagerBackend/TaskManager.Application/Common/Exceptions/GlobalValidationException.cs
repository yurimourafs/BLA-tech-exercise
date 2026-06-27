namespace TaskManager.Application.Common.Exceptions;

public class GlobalValidationException : Exception
{
    public GlobalValidationException(string message) : base(message)
    {
    }

    public GlobalValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation failures have occurred.")
    {
        Errors = errors;
    }

    public IDictionary<string, string[]>? Errors { get; }
}