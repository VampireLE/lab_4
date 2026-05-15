using Lab4.Core.Abstractions;
using Lab4.Core.Domain;
using Lab4.Core.Exceptions;

namespace Lab4.Core.Services;

public sealed class OrderService
{
    private readonly CurrencyConverter _converter;
    private readonly IOrderAuditLogger _audit;

    public OrderService(IExchangeRateProvider rates, IOrderAuditLogger audit)
    {
        _converter = new CurrencyConverter(rates);
        _audit = audit;
    }

    public decimal CalculateSubtotalRub(Order order)
    {
        var total = 0m;
        foreach (var item in order.Items)
        {
            total += item.LineTotal;
        }

        return total;
    }

    public decimal CalculateTotalRub(Order order)
    {
        OrderValidator.Validate(order);
        var subtotal = CalculateSubtotalRub(order);
        return DiscountCalculator.ApplyLoyaltyDiscount(subtotal, order.Tier);
    }

    public decimal PlaceOrder(Order order, string targetCurrency)
    {
        try
        {
            var totalRub = CalculateTotalRub(order);
            var converted = _converter.Convert(totalRub, "RUB", targetCurrency);
            _audit.LogOrderPlaced(order.Id, totalRub, targetCurrency, converted);
            return converted;
        }
        catch (OrderValidationException)
        {
            throw;
        }
        catch (CurrencyConversionException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Не удалось оформить заказ.", ex);
        }
    }
}
