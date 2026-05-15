using Lab4.Core.Abstractions;
using Lab4.Core.Exceptions;

namespace Lab4.Core.Services;

public sealed class CurrencyConverter
{
    private readonly IExchangeRateProvider _rates;

    public CurrencyConverter(IExchangeRateProvider rates) => _rates = rates;

    public decimal Convert(decimal amount, string fromCurrency, string toCurrency)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма не может быть отрицательной.");
        }

        if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
        {
            throw new CurrencyConversionException("Код валюты не может быть пустым.");
        }

        fromCurrency = fromCurrency.Trim().ToUpperInvariant();
        toCurrency = toCurrency.Trim().ToUpperInvariant();

        if (fromCurrency == toCurrency)
        {
            return amount;
        }

        try
        {
            var rate = _rates.GetRate(fromCurrency, toCurrency);
            if (rate <= 0m)
            {
                throw new CurrencyConversionException("Курс конвертации должен быть положительным.");
            }

            return Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);
        }
        catch (KeyNotFoundException ex)
        {
            throw new CurrencyConversionException(ex.Message, ex);
        }
    }
}
