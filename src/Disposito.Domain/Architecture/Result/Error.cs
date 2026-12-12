namespace Disposito.Domain.Architecture.Result;

public class Error
{
    public List<string> Messages { get; private set; } = [];
    public required ErrorType Type { get; set; }

    public Error(ErrorType type)
    {
        Type = type;
    }

    public Error(string message, ErrorType type)
    {
        Messages.Add(message);
        Type = type;
    }

    public Error(IEnumerable<string> messages, ErrorType type)
    {
        Messages.AddRange(messages);
        Type = type;
    }

    public Error AddError(string message)
    {
        Messages.Add(message);
        return this;
    }
    
    public Error AddErrors(IEnumerable<string> messages)
    {
        Messages.AddRange(messages);
        return this;
    }
}