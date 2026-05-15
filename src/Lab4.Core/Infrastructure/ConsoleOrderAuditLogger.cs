using Lab4.Core.Abstractions;

namespace Lab4.Core.Infrastructure;

public sealed class ConsoleOrderAuditLogger : IOrderAuditLogger
{
    public void LogOrderPlaced(Guid orderId, decimal totalRub, string targetCurrency, decimal convertedTotal) =>
        Console.WriteLine(
            $"[AUDIT] Заказ {orderId}: {totalRub:F2} RUB -> {convertedTotal:F2} {targetCurrency.ToUpperInvariant()}");
}
