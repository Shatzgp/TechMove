using System.Text.Json;

namespace TechMove.Web.Services;

/// <summary>
/// Consumes the free, keyless ExchangeRate-API endpoint (https://www.exchangerate-api.com/docs/free)
/// to get the current USD -> ZAR rate. Requirement 3: External API Integration (Consumption).
/// </summary>
public class CurrencyExchangeService : ICurrencyExchangeService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CurrencyExchangeService> _logger;

    // Free, no-API-key endpoint. Returns latest rates for all currencies based on USD.
    private const string ExchangeRateApiUrl = "https://open.er-api.com/v6/latest/USD";

    public CurrencyExchangeService(HttpClient httpClient, ILogger<CurrencyExchangeService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> GetUsdToZarRateAsync()
    {
        try
        {
            using var response = await _httpClient.GetAsync(ExchangeRateApiUrl);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var root = doc.RootElement;

            if (!root.TryGetProperty("rates", out var rates) ||
                !rates.TryGetProperty("ZAR", out var zarElement))
            {
                throw new InvalidOperationException("ZAR rate not found in exchange rate API response.");
            }

            return zarElement.GetDecimal();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve USD to ZAR exchange rate.");
            throw new InvalidOperationException("Unable to retrieve the current USD to ZAR exchange rate. Please try again later.", ex);
        }
    }
}
