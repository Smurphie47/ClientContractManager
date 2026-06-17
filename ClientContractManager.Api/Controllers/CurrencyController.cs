

using ClientContractManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClientContractManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly ICurrencyExchangeService _currencyExchangeService;

        public CurrencyController(ICurrencyExchangeService currencyExchangeService)
        {
            _currencyExchangeService = currencyExchangeService;
        }

        // GET: api/currency/usd-to-zar-rate
        [HttpGet("usd-to-zar-rate")]
        public async Task<IActionResult> GetUsdToZarRate()
        {
            decimal rate = await _currencyExchangeService.GetUsdToZarRateAsync();

            return Ok(new
            {
                BaseCurrency = "USD",
                TargetCurrency = "ZAR",
                ExchangeRate = rate,
                Message = "Rate retrieved using external currency exchange API."
            });
        }

        // GET: api/currency/convert-usd-to-zar?usdAmount=100
        [HttpGet("convert-usd-to-zar")]
        public async Task<IActionResult> ConvertUsdToZar([FromQuery] decimal usdAmount)
        {
            if (usdAmount <= 0)
            {
                return BadRequest(new
                {
                    Message = "USD amount must be greater than zero."
                });
            }

            decimal zarAmount = await _currencyExchangeService.ConvertUsdToZarAsync(usdAmount);

            return Ok(new
            {
                UsdAmount = usdAmount,
                ZarAmount = zarAmount,
                Message = "USD amount converted to ZAR using external currency exchange API."
            });
        }
    }
}