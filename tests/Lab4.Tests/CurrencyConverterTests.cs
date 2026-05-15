using Lab4.Core.Abstractions;
using Lab4.Core.Exceptions;
using Lab4.Core.Services;
using Moq;

namespace Lab4.Tests;

public class CurrencyConverterTests
{
    private readonly Mock<IExchangeRateProvider> _rates = new();

    [Fact]
    public void Convert_SameCurrency_ReturnsAmountUnchanged()
    {
        var sut = new CurrencyConverter(_rates.Object);
        Assert.Equal(42.5m, sut.Convert(42.5m, "rub", "RUB"));
        _rates.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, "USD")]
    [InlineData("RUB", "")]
    [InlineData("  ", "EUR")]
    public void Convert_EmptyCurrency_Throws(string? from, string to)
    {
        var sut = new CurrencyConverter(_rates.Object);
        Assert.Throws<CurrencyConversionException>(() => sut.Convert(10m, from!, to));
    }

    [Fact]
    public void Convert_NegativeAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CurrencyConverter(_rates.Object).Convert(-1m, "RUB", "USD"));

    [Fact]
    public void Convert_UsesProviderRate()
    {
        _rates.Setup(r => r.GetRate("RUB", "USD")).Returns(0.011m);
        var sut = new CurrencyConverter(_rates.Object);
        Assert.Equal(1.1m, sut.Convert(100m, "RUB", "USD"));
    }

    [Fact]
    public void Convert_UnknownCurrency_WrapsKeyNotFound()
    {
        _rates.Setup(r => r.GetRate("RUB", "GBP")).Throws(new KeyNotFoundException("Неизвестная валюта: GBP"));
        var ex = Assert.Throws<CurrencyConversionException>(() =>
            new CurrencyConverter(_rates.Object).Convert(100m, "RUB", "GBP"));
        Assert.IsType<KeyNotFoundException>(ex.InnerException);
    }

    [Fact]
    public void Convert_NonPositiveRate_Throws()
    {
        _rates.Setup(r => r.GetRate("RUB", "USD")).Returns(0m);
        Assert.Throws<CurrencyConversionException>(() =>
            new CurrencyConverter(_rates.Object).Convert(100m, "RUB", "USD"));
    }
}
