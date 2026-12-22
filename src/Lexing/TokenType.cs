namespace Lexing;

/// <summary>
///  Вид лексемы языка Step.
/// </summary>
public enum TokenType
{
    /// <summary>
    ///  Конец файла.
    /// </summary>
    EndOfFile,

    /// <summary>
    ///  Идентификатор.
    /// </summary>
    Identifier,

    /// <summary>
    ///  Целый литерал.
    /// </summary>
    IntegerLiteral,

    /// <summary>
    ///  Строковый литерал.
    /// </summary>
    StringLiteral,

    /// <summary>
    ///  Ключевое слово var.
    /// </summary>
    Var,

    /// <summary>
    ///  Ключевое слово const.
    /// </summary>
    Const,

    /// <summary>
    ///  Ключевое слово record.
    /// </summary>
    Record,

    /// <summary>
    ///  Ключевое слово int.
    /// </summary>
    IntType,

    /// <summary>
    ///  Ключевое слово string.
    /// </summary>
    StringType,

    /// <summary>
    ///  Ключевое слово boolean.
    /// </summary>
    BooleanType,

    /// <summary>
    ///  Ключевое слово func.
    /// </summary>
    Func,

    /// <summary>
    ///  Ключевое слово proc.
    /// </summary>
    Proc,

    /// <summary>
    ///  Ключевое слово return.
    /// </summary>
    Return,

    /// <summary>
    ///  Ключевое слово if.
    /// </summary>
    If,

    /// <summary>
    ///  Ключевое слово else.
    /// </summary>
    Else,

    /// <summary>
    ///  Ключевое слово while.
    /// </summary>
    While,

    /// <summary>
    ///  Логический литерал true.
    /// </summary>
    True,

    /// <summary>
    ///  Логический литерал false.
    /// </summary>
    False,

    /// <summary>
    ///  Оператор not.
    /// </summary>
    Not,

    /// <summary>
    ///  Оператор and.
    /// </summary>
    And,

    /// <summary>
    ///  Оператор or.
    /// </summary>
    Or,

    /// <summary>
    ///  Оператор +.
    /// </summary>
    Plus,

    /// <summary>
    ///  Оператор -.
    /// </summary>
    Minus,

    /// <summary>
    ///  Оператор *.
    /// </summary>
    Star,

    /// <summary>
    ///  Оператор /.
    /// </summary>
    Slash,

    /// <summary>
    ///  Остаток от деления.
    /// </summary>
    Percent,

    /// <summary>
    ///  Возведение в степень.
    /// </summary>
    Power,

    /// <summary>
    ///  Оператор ==.
    /// </summary>
    Equal,

    /// <summary>
    ///  Оператор !=.
    /// </summary>
    NotEqual,

    /// <summary>
    ///  Оператор &lt;.
    /// </summary>
    Less,

    /// <summary>
    ///  Оператор &lt;=.
    /// </summary>
    LessOrEqual,

    /// <summary>
    ///  Оператор &gt;.
    /// </summary>
    Greater,

    /// <summary>
    ///  Оператор &gt;=.
    /// </summary>
    GreaterOrEqual,

    /// <summary>
    ///  Оператор =.
    /// </summary>
    Assign,

    /// <summary>
    ///  Разделитель (.
    /// </summary>
    LeftParenthesis,

    /// <summary>
    ///  Разделитель ).
    /// </summary>
    RightParenthesis,

    /// <summary>
    ///  Разделитель {.
    /// </summary>
    LeftBrace,

    /// <summary>
    ///  Разделитель }.
    /// </summary>
    RightBrace,

    /// <summary>
    ///  Разделитель [.
    /// </summary>
    LeftBracket,

    /// <summary>
    ///  Разделитель ].
    /// </summary>
    RightBracket,

    /// <summary>
    ///  Разделитель .
    /// </summary>
    Dot,

    /// <summary>
    ///  Разделитель :.
    /// </summary>
    Colon,

    /// <summary>
    ///  Разделитель ,.
    /// </summary>
    Comma,

    /// <summary>
    ///  Разделитель ;.
    /// </summary>
    Semicolon,
}