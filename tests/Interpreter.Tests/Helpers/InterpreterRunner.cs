using System.Globalization;

namespace Interpreter.Tests.Helpers;

public static class InterpreterRunner
{
    /// <summary>
    ///  Запускает программу из временного файла с заданным стандартным вводом.
    /// </summary>
    public static (int ExitCode, string Output, string Errors) Run(string source, string input = "")
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, source);
            return RunWithArguments([path], input);
        }
        finally
        {
            File.Delete(path);
        }
    }

    public static (int ExitCode, string Output, string Errors) RunWithArguments(string[] args, string input = "")
    {
        using StringReader reader = new(input);
        using StringWriter output = new(CultureInfo.InvariantCulture) { NewLine = "\n" };
        using StringWriter errors = new(CultureInfo.InvariantCulture) { NewLine = "\n" };

        int exitCode = Program.Run(args, reader, output, errors);
        return (exitCode, output.ToString(), errors.ToString());
    }
}