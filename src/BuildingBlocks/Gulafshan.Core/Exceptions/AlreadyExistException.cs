namespace Gulafshan.Core.Exceptions;

public class AlreadyExistException : AppException
{
    public AlreadyExistException(string name, object key)
        : base("{0} with value '{1}' already exists.", name, key) { }

    public AlreadyExistException(string message)
        : base(message) { }
}
