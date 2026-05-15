using System.Text.Json;

namespace CurrencyConverter.Api.Services;

public class ExchangeRateProvider : IExchangeRateProvider
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ExchangeRateProvider> _logger;
    private readonly object _lock = new();
    private Dictionary<string, decimal> _rates = new();
    private DateTime _lastLoadedUtc = DateTime.MinValue;

    public ExchangeRateProvider(IWebHostEnvironment environment, ILogger<ExchangeRateProvider> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public decimal? GetRate(string sourceCurrency, string targetCurrency)
    {
        LoadRatesIfRequired();

        var key = $"{sourceCurrency.ToUpperInvariant()}_TO_{targetCurrency.ToUpperInvariant()}";

        var environmentValue = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            if (decimal.TryParse(environmentValue, out var envRate) && envRate > 0)
            {
                _logger.LogInformation("Using environment variable override for {RateKey}", key);
                return envRate;
            }

            _logger.LogWarning("Invalid environment variable value found for {RateKey}: {Value}", key, environmentValue);
        }

        return _rates.TryGetValue(key, out var fileRate) ? fileRate : null;
    }

    private void LoadRatesIfRequired()
    {
        var filePath = Path.Combine(_environment.ContentRootPath, "exchangeRates.json");

        if (!File.Exists(filePath))
        {
            _logger.LogError("Exchange rates file was not found at {FilePath}", filePath);
            _rates = new Dictionary<string, decimal>();
            return;
        }

        var lastModifiedUtc = File.GetLastWriteTimeUtc(filePath);
        if (_rates.Any() && lastModifiedUtc <= _lastLoadedUtc)
        {
            return;
        }

        lock (_lock)
        {
            lastModifiedUtc = File.GetLastWriteTimeUtc(filePath);
            if (_rates.Any() && lastModifiedUtc <= _lastLoadedUtc)
            {
                return;
            }

            var json = File.ReadAllText(filePath);
            var rates = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json);
            _rates = rates ?? new Dictionary<string, decimal>();
            _lastLoadedUtc = lastModifiedUtc;

            _logger.LogInformation("Exchange rates loaded from local file. Total rates: {RateCount}", _rates.Count);
        }
    }
}
