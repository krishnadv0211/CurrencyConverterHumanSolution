# Currency Converter API

A simple ASP.NET Core 6 Web API for converting amounts between USD, INR and EUR.

## Features

- `GET /convert` endpoint
- Supports USD, INR and EUR conversion pairs
- Reads exchange rates from `exchangeRates.json`
- Allows environment variable overrides for exchange rates
- Reloads `exchangeRates.json` when the file changes, without restarting the app
- Basic logging for successful conversions and errors
- Unit tests for conversion logic and edge cases

## Tech Stack

- .NET 6
- ASP.NET Core Web API
- xUnit
- Moq

## How to Run

```bash
cd CurrencyConverter.Api
dotnet run
```

The API will start locally. You can test it using Swagger or a browser/Postman.

Example request:

```http
GET https://localhost:5001/convert?sourceCurrency=USD&targetCurrency=INR&amount=10
```

Example response:

```json
{
  "exchangeRate": 74.00,
  "convertedAmount": 740.00
}
```

## Exchange Rates

The default exchange rates are stored in `CurrencyConverter.Api/exchangeRates.json`.

```json
{
  "USD_TO_INR": 74.00,
  "INR_TO_USD": 0.013,
  "USD_TO_EUR": 0.85,
  "EUR_TO_USD": 1.18,
  "INR_TO_EUR": 0.011,
  "EUR_TO_INR": 88.00
}
```

## Environment Variable Override

Any rate can be overridden using an environment variable.

Example:

### Windows PowerShell

```powershell
$env:USD_TO_INR="81.00"
dotnet run
```

### macOS/Linux

```bash
export USD_TO_INR=81.00
dotnet run
```

Now the API will use `81.00` for USD to INR instead of the value in the JSON file.

## Dynamic Configuration

The application checks the last modified time of `exchangeRates.json`. If the file is updated, the latest rates are loaded automatically on the next conversion request. This allows changing rates without restarting the application.

Environment variables are also checked during each request, so an updated environment variable value will be used when the process receives it.

## Running Tests

From the root folder:

```bash
dotnet test
```

## Error Handling

Invalid requests return a `400 Bad Request` response with a clear message.

Examples:

```json
{
  "message": "Amount must be greater than zero."
}
```

```json
{
  "message": "Currency conversion from USD to GBP is not supported."
}
```

## Design Notes

The conversion logic is kept inside `CurrencyConverterService` so that it is easy to unit test. The API controller only handles HTTP request/response concerns. Exchange rate loading is handled separately by `ExchangeRateProvider`, which keeps the code cleaner and easier to maintain.
