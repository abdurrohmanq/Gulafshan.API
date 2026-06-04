namespace Gulafshan.Core.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string name, object key)
        : base("{0} with id '{1}' was not found.", name, key) { }

    public NotFoundException(string message)
        : base(message) { }
}
