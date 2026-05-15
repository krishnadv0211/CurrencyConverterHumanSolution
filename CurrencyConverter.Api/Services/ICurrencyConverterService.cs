using CurrencyConverter.Api.Models;

namespace CurrencyConverter.Api.Services;

public interface ICurrencyConverterService
{
    ConversionResponse Convert(string sourceCurrency, string targetCurrency, decimal amount);
}
