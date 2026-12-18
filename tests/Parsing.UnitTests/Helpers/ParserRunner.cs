using Lexing;

namespace Parsing.UnitTests.Helpers;

public static class ParserRunner
{
    public static IReadOnlyList<Instruction> Parse(string source)
    {
        Lexer lexer = new(source);
        Parser parser = new(lexer);
        return parser.ParseProgram();
    }
}