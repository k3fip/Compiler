using System.Text;

using Ast;

using Execution;

using Lexing;

using Parsing;

namespace Interpreter;

/// <summary>
///  Точка входа консольного интерпретатора Step.
/// </summary>
public static class Program
{
    public static int Main(string[] args)
    {
        return Run(args, Console.In, Console.Out, Console.Error);
    }

    public static int Run(string[] args, TextReader input, TextWriter output, TextWriter error)
    {
        if (args.Length != 1)
        {
            error.WriteLine("Usage: Interpreter <source-file>");
            return 1;
        }

        try
        {
            Lexer lexer = Lexer.FromFile(args[0]);
            return RunProgram(lexer, input, output, error);
        }
        catch (DecoderFallbackException)
        {
            error.WriteLine("Source file is not valid UTF-8.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            error.WriteLine($"I/O error while processing '{args[0]}'.");
        }
        catch (Exception ex) when (ex is LexicalException or SyntaxException)
        {
            error.WriteLine(ex.Message);
        }

        return 1;
    }

    private static int RunProgram(Lexer lexer, TextReader input, TextWriter output, TextWriter error)
    {
        Parser parser = new(lexer);
        ProgramNode program = parser.ParseProgram();
        try
        {
            Evaluator.Execute(program, input, output);
            return 0;
        }
        catch (SemanticException ex)
        {
            (int line, int column) = lexer.GetLocation(ex.Position);
            error.WriteLine($"Semantic error at line {line}, column {column}: {ex.Message}");
            return 1;
        }
        catch (RuntimeException ex)
        {
            (int line, int column) = lexer.GetLocation(ex.Position);
            error.WriteLine($"Runtime error at line {line}, column {column}: {ex.Message}");
            return 1;
        }
    }
}