using TechMove.Web.Services;
using Xunit;

namespace TechMove.Tests;

public class CurrencyCalculationTests
{
    [Theory]
    [InlineData(100, 18.50, 1850.00)]
    [InlineData(1, 19.023, 19.02)]      // rounds down
    [InlineData(1, 19.025, 19.03)]      // rounds up (away from zero at midpoint)
    [InlineData(250.50, 18.75, 4696.88)]
    public void ConvertUsdToZar_GivenRate_ReturnsCorrectRoundedAmount(decimal usd, decimal rate, decimal expectedZar)
    {
        var result = CurrencyCalculator.ConvertUsdToZar(usd, rate);

        Assert.Equal(expectedZar, result);
    }

    [Fact]
    public void ConvertUsdToZar_ZeroRate_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CurrencyCalculator.ConvertUsdToZar(100m, 0m));
    }

    [Fact]
    public void ConvertUsdToZar_NegativeRate_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CurrencyCalculator.ConvertUsdToZar(100m, -5m));
    }

    [Fact]
    public void ConvertUsdToZar_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CurrencyCalculator.ConvertUsdToZar(-10m, 18.5m));
    }

    [Fact]
    public void ConvertUsdToZar_ZeroAmount_ReturnsZero()
    {
        var result = CurrencyCalculator.ConvertUsdToZar(0m, 18.5m);

        Assert.Equal(0m, result);
    }
}
