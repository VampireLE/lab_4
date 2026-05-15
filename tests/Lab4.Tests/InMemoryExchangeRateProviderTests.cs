using Lab4.Core.Services;

namespace Lab4.Tests;

public class InMemoryExchangeRateProviderTests
{
    private readonly InMemoryExchangeRateProvider _sut = new();

    [Fact]
    public void GetRate_SameCurrency_ReturnsOne() =>
        Assert.Equal(1m, _sut.GetRate("rub", "RUB"));

    [Fact]
    public void GetRate_RubToUsd_ReturnsPositiveRate()
    {
        var rate = _sut.GetRate("RUB", "USD");
        Assert.True(rate > 0m);
    }

    [Theory]
    [InlineData("GBP", "RUB")]
    [InlineData("RUB", "JPY")]
    public void GetRate_UnknownCurrency_Throws(string from, string to) =>
        Assert.Throws<KeyNotFoundException>(() => _sut.GetRate(from, to));
}
