using CurrencyConverter.Api.Services;
using Moq;
using Xunit;

namespace CurrencyConverter.Tests;

public class CurrencyConverterServiceTests
{
    [Fact]
    public void Convert_WhenValidInput_ReturnsConvertedAmount()
    {
        var provider = new Mock<IExchangeRateProvider>();
        provider.Setup(x => x.GetRate("USD", "INR")).Returns(74.00m);
        var service = new CurrencyConverterService(provider.Object);

        var result = service.Convert("USD", "INR", 10);

        Assert.Equal(74.00m, result.ExchangeRate);
        Assert.Equal(740.00m, result.ConvertedAmount);
    }

    [Fact]
    public void Convert_WhenCurrencyCodesAreLowercase_ConvertsSuccessfully()
    {
        var provider = new Mock<IExchangeRateProvider>();
        provider.Setup(x => x.GetRate("USD", "EUR")).Returns(0.85m);
        var service = new CurrencyConverterService(provider.Object);

        var result = service.Convert("usd", "eur", 100);

        Assert.Equal(0.85m, result.ExchangeRate);
        Assert.Equal(85.00m, result.ConvertedAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Convert_WhenAmountIsZeroOrNegative_ThrowsArgumentException(decimal amount)
    {
        var provider = new Mock<IExchangeRateProvider>();
        var service = new CurrencyConverterService(provider.Object);

        var exception = Assert.Throws<ArgumentException>(() => service.Convert("USD", "INR", amount));

        Assert.Equal("Amount must be greater than zero.", exception.Message);
    }

    [Fact]
    public void Convert_WhenSourceCurrencyIsEmpty_ThrowsArgumentException()
    {
        var provider = new Mock<IExchangeRateProvider>();
        var service = new CurrencyConverterService(provider.Object);

        var exception = Assert.Throws<ArgumentException>(() => service.Convert("", "INR", 10));

        Assert.Equal("Source currency is required.", exception.Message);
    }

    [Fact]
    public void Convert_WhenTargetCurrencyIsEmpty_ThrowsArgumentException()
    {
        var provider = new Mock<IExchangeRateProvider>();
        var service = new CurrencyConverterService(provider.Object);

        var exception = Assert.Throws<ArgumentException>(() => service.Convert("USD", "", 10));

        Assert.Equal("Target currency is required.", exception.Message);
    }

    [Fact]
    public void Convert_WhenCurrenciesAreSame_ThrowsArgumentException()
    {
        var provider = new Mock<IExchangeRateProvider>();
        var service = new CurrencyConverterService(provider.Object);

        var exception = Assert.Throws<ArgumentException>(() => service.Convert("USD", "USD", 10));

        Assert.Equal("Source and target currencies cannot be the same.", exception.Message);
    }

    [Fact]
    public void Convert_WhenCurrencyPairIsUnsupported_ThrowsArgumentException()
    {
        var provider = new Mock<IExchangeRateProvider>();
        provider.Setup(x => x.GetRate("USD", "GBP")).Returns((decimal?)null);
        var service = new CurrencyConverterService(provider.Object);

        var exception = Assert.Throws<ArgumentException>(() => service.Convert("USD", "GBP", 10));

        Assert.Equal("Currency conversion from USD to GBP is not supported.", exception.Message);
    }

    [Fact]
    public void Convert_WhenResultHasMoreThanTwoDecimals_RoundsConvertedAmount()
    {
        var provider = new Mock<IExchangeRateProvider>();
        provider.Setup(x => x.GetRate("INR", "USD")).Returns(0.013m);
        var service = new CurrencyConverterService(provider.Object);

        var result = service.Convert("INR", "USD", 123);

        Assert.Equal(0.013m, result.ExchangeRate);
        Assert.Equal(1.60m, result.ConvertedAmount);
    }
}
