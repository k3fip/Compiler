namespace Lexing.UnitTests.Helpers;

public static class LexerRunner
{
    /// <summary>
    ///  Возвращает все лексемы текста без EndOfFile в виде пар «вид, значение».
    /// </summary>
    public static List<(TokenType Type, string Value)> Tokenize(string source)
    {
        Lexer lexer = new(source);
        List<(TokenType Type, string Value)> tokens = [];
        for (Token token = lexer.ReadToken(); token.Type != TokenType.EndOfFile; token = lexer.ReadToken())
        {
            tokens.Add((token.Type, token.Value));
        }

        return tokens;
    }
}