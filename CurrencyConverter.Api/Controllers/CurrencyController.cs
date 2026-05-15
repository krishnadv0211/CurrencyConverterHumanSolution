using CurrencyConverter.Api.Models;
using CurrencyConverter.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Api.Controllers;

[ApiController]
public class CurrencyController : ControllerBase
{
    private readonly ICurrencyConverterService _currencyConverterService;
    private readonly ILogger<CurrencyController> _logger;

    public CurrencyController(
        ICurrencyConverterService currencyConverterService,
        ILogger<CurrencyController> logger)
    {
        _currencyConverterService = currencyConverterService;
        _logger = logger;
    }

    [HttpGet("convert")]
    public IActionResult Convert(
        [FromQuery] string sourceCurrency,
        [FromQuery] string targetCurrency,
        [FromQuery] decimal amount)
    {
        try
        {
            var result = _currencyConverterService.Convert(sourceCurrency, targetCurrency, amount);

            _logger.LogInformation(
                "Converted {Amount} from {SourceCurrency} to {TargetCurrency}. Rate: {ExchangeRate}, Result: {ConvertedAmount}",
                amount,
                sourceCurrency,
                targetCurrency,
                result.ExchangeRate,
                result.ConvertedAmount);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid conversion request received.");
            return BadRequest(new ErrorResponse { Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while converting currency.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new ErrorResponse { Message = "Something went wrong while processing the request." });
        }
    }
}
