using Lab4.Core.Domain;
using Lab4.Core.Infrastructure;

namespace Lab4.Tests;

public class DomainAndInfrastructureTests
{
    [Fact]
    public void OrderItem_LineTotal_MultipliesQuantityAndPrice() =>
        Assert.Equal(300m, new OrderItem("Тур", 3, 100m).LineTotal);

    [Fact]
    public void Order_ExposesReadOnlyItems()
    {
        var order = new Order(Guid.NewGuid(), LoyaltyTier.Platinum, new[] { new OrderItem("VIP", 1, 1m) });
        Assert.Single(order.Items);
        Assert.Equal(LoyaltyTier.Platinum, order.Tier);
    }

    [Fact]
    public void ConsoleOrderAuditLogger_WritesToConsole()
    {
        var id = Guid.NewGuid();
        var logger = new ConsoleOrderAuditLogger();
        var sw = new StringWriter();
        var original = Console.Out;
        try
        {
            Console.SetOut(sw);
            logger.LogOrderPlaced(id, 100m, "eur", 1.02m);
        }
        finally
        {
            Console.SetOut(original);
        }

        var output = sw.ToString();
        Assert.Contains(id.ToString(), output);
        Assert.Contains("EUR", output);
    }
}
