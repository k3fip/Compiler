using Xunit;

namespace Execution.UnitTests;

public class SemanticExceptionTest
{
    [Fact]
    public void Supports_standard_semantic_exception_constructors()
    {
        InvalidOperationException inner = new();

        Assert.NotEmpty(new SemanticException().Message);
        Assert.Equal("reason", new SemanticException("reason").Message);
        Assert.Same(inner, new SemanticException("reason", inner).InnerException);
    }
}