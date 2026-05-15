using Lab4.Core.Abstractions;
using Lab4.Core.Domain;
using Lab4.Core.Exceptions;
using Lab4.Core.Services;
using Moq;

namespace Lab4.Tests;

public class OrderServiceTests
{
    private readonly Mock<IExchangeRateProvider> _rates = new();
    private readonly Mock<IOrderAuditLogger> _audit = new();

    private OrderService CreateSut() => new(_rates.Object, _audit.Object);

    private static Order ValidOrder(LoyaltyTier tier = LoyaltyTier.Gold) =>
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), tier, new[]
        {
            new OrderItem("Номер", 1, 1000m),
            new OrderItem("Завтрак", 2, 100m)
        });

    [Fact]
    public void CalculateSubtotalRub_SumsLineTotals()
    {
        var sut = CreateSut();
        Assert.Equal(1200m, sut.CalculateSubtotalRub(ValidOrder()));
    }

    [Fact]
    public void CalculateTotalRub_AppliesDiscount()
    {
        var sut = CreateSut();
        Assert.Equal(1080m, sut.CalculateTotalRub(ValidOrder(LoyaltyTier.Gold)));
    }

    [Fact]
    public void CalculateTotalRub_InvalidOrder_Throws()
    {
        var empty = new Order(Guid.NewGuid(), LoyaltyTier.Standard, Array.Empty<OrderItem>());
        Assert.Throws<OrderValidationException>(() => CreateSut().CalculateTotalRub(empty));
    }

    [Fact]
    public void PlaceOrder_Success_LogsAndReturnsConvertedTotal()
    {
        _rates.Setup(r => r.GetRate("RUB", "USD")).Returns(0.01m);
        var order = ValidOrder();
        var sut = CreateSut();

        var result = sut.PlaceOrder(order, "usd");

        Assert.Equal(10.8m, result);
        _audit.Verify(
            a => a.LogOrderPlaced(order.Id, 1080m, "usd", 10.8m),
            Times.Once);
    }

    [Fact]
    public void PlaceOrder_SameCurrency_NoRateLookupNeededForConversion()
    {
        var order = ValidOrder(LoyaltyTier.Standard);
        var sut = CreateSut();
        var result = sut.PlaceOrder(order, "RUB");
        Assert.Equal(1200m, result);
        _rates.Verify(r => r.GetRate(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void PlaceOrder_ConversionFails_ThrowsCurrencyConversionException()
    {
        _rates.Setup(r => r.GetRate("RUB", "EUR")).Throws(new KeyNotFoundException("bad"));
        Assert.Throws<CurrencyConversionException>(() =>
            CreateSut().PlaceOrder(ValidOrder(), "EUR"));
    }

    [Fact]
    public void PlaceOrder_InvalidOrder_ThrowsValidationException()
    {
        var empty = new Order(Guid.NewGuid(), LoyaltyTier.Standard, Array.Empty<OrderItem>());
        Assert.Throws<OrderValidationException>(() => CreateSut().PlaceOrder(empty, "RUB"));
    }

    [Fact]
    public void PlaceOrder_UnexpectedError_WrapsInvalidOperation()
    {
        _rates.Setup(r => r.GetRate("RUB", "USD")).Throws(new InvalidOperationException("db down"));
        var ex = Assert.Throws<InvalidOperationException>(() =>
            CreateSut().PlaceOrder(ValidOrder(), "USD"));
        Assert.NotNull(ex.InnerException);
    }
}
