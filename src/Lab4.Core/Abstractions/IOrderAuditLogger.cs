namespace Lab4.Core.Abstractions;

public interface IOrderAuditLogger
{
    void LogOrderPlaced(Guid orderId, decimal totalRub, string targetCurrency, decimal convertedTotal);
}
