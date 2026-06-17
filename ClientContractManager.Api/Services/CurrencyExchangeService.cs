using System.Text.Json;

namespace ClientContractManager.Api.Services
{
    public class CurrencyExchangeService : ICurrencyExchangeService
    {
        private readonly HttpClient _httpClient;

        public CurrencyExchangeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            try
            {
                string url = "https://open.er-api.com/v6/latest/USD";

                string json = await _httpClient.GetStringAsync(url);

                using JsonDocument document = JsonDocument.Parse(json);

                decimal zarRate = document
                    .RootElement
                    .GetProperty("rates")
                    .GetProperty("ZAR")
                    .GetDecimal();

                return zarRate;
            }
            catch
            {
                // Fallback rate for demo/testing if the external API is unavailable
                return 18.50m;
            }
        }

        public async Task<decimal> ConvertUsdToZarAsync(decimal usdAmount)
        {
            if (usdAmount <= 0)
            {
                throw new ArgumentException("USD amount must be greater than zero.");
            }

            decimal rate = await GetUsdToZarRateAsync();

            return Math.Round(usdAmount * rate, 2);
        }
    }
}