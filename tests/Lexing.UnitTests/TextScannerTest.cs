using Xunit;

namespace Lexing.UnitTests;

public class TextScannerTest
{
    [Fact]
    public void Can_peek_and_advance()
    {
        TextScanner scanner = new("abc");

        Assert.Equal('c', scanner.Peek(2));
        scanner.Advance(2);

        Assert.Equal('c', scanner.Peek());
        Assert.Null(scanner.Peek(1));
    }

    [Fact]
    public void Does_not_advance_past_end()
    {
        TextScanner scanner = new("a");

        scanner.Advance(5);

        Assert.Equal(1, scanner.Position);
    }

    [Fact]
    public void Handles_large_offsets_after_advancing()
    {
        TextScanner scanner = new("abc");
        scanner.Advance();

        Assert.Null(scanner.Peek(int.MaxValue));
        scanner.Advance(int.MaxValue);
        Assert.Equal(3, scanner.Position);
    }

    [Fact]
    public void Cannot_move_or_look_backwards()
    {
        TextScanner scanner = new("a");

        Assert.Throws<ArgumentOutOfRangeException>(() => scanner.Advance(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => scanner.Peek(-1));
    }
}