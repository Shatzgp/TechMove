namespace TechMove.Web.Services;

public interface ICurrencyExchangeService
{
    /// <summary>
    /// Calls the external exchange rate API and returns the current USD -> ZAR rate.
    /// </summary>
    Task<decimal> GetUsdToZarRateAsync();
}
