namespace Parsing;

/// <summary>
///  Ошибка синтаксиса с указанием строки и столбца в исходном тексте.
/// </summary>
public sealed class SyntaxException : Exception
{
    public SyntaxException()
    {
    }

    public SyntaxException(string message)
        : base(message)
    {
    }

    public SyntaxException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SyntaxException(string reason, int line, int column)
        : base($"Syntax error at line {line}, column {column}: {reason}")
    {
        Line = line;
        Column = column;
    }

    public int Line { get; }

    public int Column { get; }
}