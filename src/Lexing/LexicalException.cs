namespace Lexing;

/// <summary>
///  Лексическая ошибка с указанием строки и столбца (нумерация с единицы).
/// </summary>
public sealed class LexicalException : Exception
{
    public LexicalException()
    {
    }

    public LexicalException(string message)
        : base(message)
    {
    }

    public LexicalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public LexicalException(string reason, int line, int column)
        : base($"{reason} at line {line}, column {column}")
    {
        Line = line;
        Column = column;
    }

    public int Line { get; }

    public int Column { get; }
}