using Lab4.Core.Domain;

namespace Lab4.Core.Services;

public static class DiscountCalculator
{
    public static decimal ApplyLoyaltyDiscount(decimal amountRub, LoyaltyTier tier)
    {
        if (amountRub < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amountRub), "Сумма не может быть отрицательной.");
        }

        if (amountRub == 0m)
        {
            return 0m;
        }

        var percent = tier switch
        {
            LoyaltyTier.Standard => 0m,
            LoyaltyTier.Silver => 5m,
            LoyaltyTier.Gold => 10m,
            LoyaltyTier.Platinum => 15m,
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Неизвестный уровень лояльности.")
        };

        return Math.Round(amountRub * (1m - percent / 100m), 2, MidpointRounding.AwayFromZero);
    }
}
