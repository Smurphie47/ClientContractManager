namespace ClientContractManager.Api.Services
{
    public interface ICurrencyExchangeService
    {
        Task<decimal> GetUsdToZarRateAsync();

        Task<decimal> ConvertUsdToZarAsync(decimal usdAmount);
    }
}
