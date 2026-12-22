namespace Execution;

/// <summary>
///  Семантическая ошибка с позицией узла AST в исходном тексте.
/// </summary>
public sealed class SemanticException : Exception
{
    public SemanticException()
    {
    }

    public SemanticException(string message)
        : base(message)
    {
    }

    public SemanticException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SemanticException(string reason, int position)
        : base(reason)
    {
        Position = position;
    }

    public int Position { get; }
}