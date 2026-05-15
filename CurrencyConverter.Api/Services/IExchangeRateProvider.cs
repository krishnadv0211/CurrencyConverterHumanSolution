namespace CurrencyConverter.Api.Services;

public interface IExchangeRateProvider
{
    decimal? GetRate(string sourceCurrency, string targetCurrency);
}
