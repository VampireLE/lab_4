using Lab4.Core.Exceptions;

namespace Lab4.Tests;

public class ExceptionTests
{
    [Fact]
    public void CurrencyConversionException_WithInner_PreservesMessage()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new CurrencyConversionException("outer", inner);
        Assert.Equal("outer", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }
}
