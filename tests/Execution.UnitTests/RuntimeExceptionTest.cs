using Xunit;

namespace Execution.UnitTests;

public class RuntimeExceptionTest
{
    [Fact]
    public void Supports_standard_runtime_exception_constructors()
    {
        InvalidOperationException inner = new();

        Assert.NotEmpty(new RuntimeException().Message);
        Assert.Equal("reason", new RuntimeException("reason").Message);
        Assert.Same(inner, new RuntimeException("reason", inner).InnerException);
    }
}