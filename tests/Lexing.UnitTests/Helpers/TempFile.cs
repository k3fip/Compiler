namespace Lexing.UnitTests.Helpers;

/// <summary>
///  Временный файл, существующий на время работы теста.
/// </summary>
public sealed class TempFile : IDisposable
{
    private TempFile(string path)
    {
        Path = path;
    }

    public string Path { get; }

    public static TempFile Create(byte[] contents)
    {
        string path = System.IO.Path.GetTempFileName();
        File.WriteAllBytes(path, contents);
        return new TempFile(path);
    }

    public void Dispose()
    {
        File.Delete(Path);
    }
}