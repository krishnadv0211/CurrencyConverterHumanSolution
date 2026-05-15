using CurrencyConverter.Api.Models;

namespace CurrencyConverter.Api.Services;

public class CurrencyConverterService : ICurrencyConverterService
{
    private readonly IExchangeRateProvider _exchangeRateProvider;

    public CurrencyConverterService(IExchangeRateProvider exchangeRateProvider)
    {
        _exchangeRateProvider = exchangeRateProvider;
    }

    public ConversionResponse Convert(string sourceCurrency, string targetCurrency, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(sourceCurrency))
        {
            throw new ArgumentException("Source currency is required.");
        }

        if (string.IsNullOrWhiteSpace(targetCurrency))
        {
            throw new ArgumentException("Target currency is required.");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        sourceCurrency = sourceCurrency.Trim().ToUpperInvariant();
        targetCurrency = targetCurrency.Trim().ToUpperInvariant();

        if (sourceCurrency == targetCurrency)
        {
            throw new ArgumentException("Source and target currencies cannot be the same.");
        }

        var rate = _exchangeRateProvider.GetRate(sourceCurrency, targetCurrency);
        if (rate is null)
        {
            throw new ArgumentException($"Currency conversion from {sourceCurrency} to {targetCurrency} is not supported.");
        }

        return new ConversionResponse
        {
            ExchangeRate = rate.Value,
            ConvertedAmount = Math.Round(amount * rate.Value, 2)
        };
    }
}
