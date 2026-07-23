namespace TechMove.Web.Services;

/// <summary>
/// Pure, side-effect-free currency math. Kept separate from the HTTP-calling
/// exchange rate service so it can be unit tested without mocking HttpClient.
/// </summary>
public static class CurrencyCalculator
{
    /// <summary>
    /// Converts a USD amount to ZAR given a rate, rounded to 2 decimal places
    /// (standard currency rounding).
    /// </summary>
    public static decimal ConvertUsdToZar(decimal amountUsd, decimal usdToZarRate)
    {
        if (amountUsd < 0)
            throw new ArgumentOutOfRangeException(nameof(amountUsd), "Amount cannot be negative.");

        if (usdToZarRate <= 0)
            throw new ArgumentOutOfRangeException(nameof(usdToZarRate), "Exchange rate must be greater than zero.");

        return Math.Round(amountUsd * usdToZarRate, 2, MidpointRounding.AwayFromZero);
    }
}
