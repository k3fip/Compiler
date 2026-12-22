namespace Execution;

/// <summary>
///  Ошибка выполнения с позицией узла AST в исходном тексте.
/// </summary>
public sealed class RuntimeException : Exception
{
    public RuntimeException()
    {
    }

    public RuntimeException(string message)
        : base(message)
    {
    }

    public RuntimeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public RuntimeException(string reason, int position)
        : base(reason)
    {
        Position = position;
    }

    public RuntimeException(string reason, int position, Exception innerException)
        : base(reason, innerException)
    {
        Position = position;
    }

    public int Position { get; }
}