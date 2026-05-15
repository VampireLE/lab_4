using Lab4.Core.Domain;
using Lab4.Core.Infrastructure;
using Lab4.Core.Services;

var rates = new InMemoryExchangeRateProvider();
var service = new OrderService(rates, new ConsoleOrderAuditLogger());

var order = new Order(
    Guid.NewGuid(),
    LoyaltyTier.Gold,
    new[]
    {
        new OrderItem("Номер «Стандарт»", 2, 4500m),
        new OrderItem("Завтрак", 2, 800m)
    });

var totalUsd = service.PlaceOrder(order, "USD");
Console.WriteLine($"Итого к оплате: {totalUsd:F2} USD");
