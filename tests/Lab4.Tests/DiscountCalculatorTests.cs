using Lab4.Core.Domain;
using Lab4.Core.Services;

namespace Lab4.Tests;

public class DiscountCalculatorTests
{
    [Theory]
    [InlineData(1000, LoyaltyTier.Standard, 1000)]
    [InlineData(1000, LoyaltyTier.Silver, 950)]
    [InlineData(1000, LoyaltyTier.Gold, 900)]
    [InlineData(1000, LoyaltyTier.Platinum, 850)]
    public void ApplyLoyaltyDiscount_ReturnsExpected(decimal amount, LoyaltyTier tier, decimal expected) =>
        Assert.Equal(expected, DiscountCalculator.ApplyLoyaltyDiscount(amount, tier));

    [Fact]
    public void ApplyLoyaltyDiscount_ZeroAmount_ReturnsZero() =>
        Assert.Equal(0m, DiscountCalculator.ApplyLoyaltyDiscount(0m, LoyaltyTier.Gold));

    [Fact]
    public void ApplyLoyaltyDiscount_NegativeAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DiscountCalculator.ApplyLoyaltyDiscount(-1m, LoyaltyTier.Standard));

    [Fact]
    public void ApplyLoyaltyDiscount_InvalidTier_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DiscountCalculator.ApplyLoyaltyDiscount(100m, (LoyaltyTier)99));
}
