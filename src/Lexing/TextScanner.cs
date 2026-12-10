using System.Text;

namespace Lexing;

/// <summary>
///  Посимвольное чтение исходного текста. Позиция чтения может только увеличиваться.
/// </summary>
public sealed class TextScanner
{
    private readonly string _text;

    public TextScanner(string text)
    {
        _text = text;
    }

    public int Position { get; private set; }

    /// <summary>
    ///  Возвращает символ на расстоянии offset от позиции чтения либо null за концом текста.
    /// </summary>
    public char? Peek(int offset = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);

        int index = Position + offset;
        return index < _text.Length ? _text[index] : null;
    }

    public void Advance(int count = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        Position = Math.Min(Position + count, _text.Length);
    }

    /// <summary>
    ///  Возвращает текст от позиции start до позиции чтения.
    /// </summary>
    public string GetTextFrom(int start)
    {
        return _text[start..Position];
    }

    /// <summary>
    ///  Вычисляет номера строки и столбца для позиции в тексте.
    /// </summary>
    public (int Line, int Column) GetLocation(int position)
    {
        int line = 1;
        int column = 1;
        for (int i = 0; i < position; ++i)
        {
            // В паре CR LF строка заканчивается на LF.
            bool isLineEnd = _text[i] == '\n' || (_text[i] == '\r' && (i + 1 >= _text.Length || _text[i + 1] != '\n'));
            if (isLineEnd)
            {
                ++line;
                column = 1;
            }
            else
            {
                ++column;
            }
        }

        return (line, column);
    }

    /// <summary>
    ///  Возвращает символ Unicode, начинающийся в указанной позиции.
    /// </summary>
    public int GetCodePoint(int position)
    {
        Rune.DecodeFromUtf16(_text.AsSpan(position), out Rune rune, out _);
        return rune.Value;
    }
}