namespace CarStore.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(
        string message,
        string type,
        string title,
        int status,
        IReadOnlyDictionary<string, string[]>? errors = null) : base(message)
    {
        Type = type;
        Title = title;
        Status = status;
        Errors = errors;
    }

    public string Type { get; }
    public string Title { get; }
    public int Status { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }
}
