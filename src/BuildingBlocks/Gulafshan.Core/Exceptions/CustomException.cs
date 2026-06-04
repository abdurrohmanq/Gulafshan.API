namespace Gulafshan.Core.Exceptions;

public class CustomException : AppException
{
    public int StatusCode { get; }

    public CustomException(string message, int statusCode = 400)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
