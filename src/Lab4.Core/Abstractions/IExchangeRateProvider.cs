namespace Lab4.Core.Abstractions;

public interface IExchangeRateProvider
{
    decimal GetRate(string fromCurrency, string toCurrency);
}
