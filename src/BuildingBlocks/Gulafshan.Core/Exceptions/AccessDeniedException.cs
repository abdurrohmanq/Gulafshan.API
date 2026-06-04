namespace Gulafshan.Core.Exceptions;

public class AccessDeniedException : AppException
{
    public AccessDeniedException()
        : base("Access denied.") { }

    public AccessDeniedException(string message)
        : base(message) { }
}
