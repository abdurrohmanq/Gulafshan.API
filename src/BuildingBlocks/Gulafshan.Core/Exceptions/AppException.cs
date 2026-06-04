namespace Gulafshan.Core.Exceptions;

public class AppException : Exception
{
    public string MessageFormat { get; }
    public object[] Args { get; }

    public AppException(string messageFormat, params object[] args)
        : base(string.Format(messageFormat, args))
    {
        MessageFormat = messageFormat;
        Args = args;
    }
}
