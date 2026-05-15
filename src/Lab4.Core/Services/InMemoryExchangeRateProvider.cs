namespace Lab4.Core.Services;

public sealed class InMemoryExchangeRateProvider : Abstractions.IExchangeRateProvider
{
    private static readonly Dictionary<string, decimal> RubPerUnit = new(StringComparer.OrdinalIgnoreCase)
    {
        ["RUB"] = 1m,
        ["USD"] = 90m,
        ["EUR"] = 98m
    };

    public decimal GetRate(string fromCurrency, string toCurrency)
    {
        if (!RubPerUnit.TryGetValue(fromCurrency, out var fromRub))
        {
            throw new KeyNotFoundException($"Неизвестная валюта: {fromCurrency}");
        }

        if (!RubPerUnit.TryGetValue(toCurrency, out var toRub))
        {
            throw new KeyNotFoundException($"Неизвестная валюта: {toCurrency}");
        }

        return fromRub / toRub;
    }
}
