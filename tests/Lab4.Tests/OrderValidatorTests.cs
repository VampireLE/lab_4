using Lab4.Core.Domain;
using Lab4.Core.Exceptions;
using Lab4.Core.Services;

namespace Lab4.Tests;

public class OrderValidatorTests
{
    [Fact]
    public void Validate_EmptyItems_Throws() =>
        Assert.Throws<OrderValidationException>(() =>
            OrderValidator.Validate(new Order(Guid.NewGuid(), LoyaltyTier.Standard, Array.Empty<OrderItem>())));

    [Fact]
    public void Validate_BlankName_Throws()
    {
        var order = new Order(Guid.NewGuid(), LoyaltyTier.Standard, new[] { new OrderItem("  ", 1, 10m) });
        Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
    }

    [Fact]
    public void Validate_NonPositiveQuantity_Throws()
    {
        var order = new Order(Guid.NewGuid(), LoyaltyTier.Standard, new[] { new OrderItem("Услуга", 0, 10m) });
        var ex = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
        Assert.Contains("Услуга", ex.Message);
    }

    [Fact]
    public void Validate_NegativePrice_Throws()
    {
        var order = new Order(Guid.NewGuid(), LoyaltyTier.Standard, new[] { new OrderItem("Минибар", 1, -1m) });
        Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
    }

    [Fact]
    public void Validate_ValidOrder_DoesNotThrow()
    {
        var order = new Order(Guid.NewGuid(), LoyaltyTier.Silver, new[] { new OrderItem("SPA", 1, 2500m) });
        OrderValidator.Validate(order);
    }
}
