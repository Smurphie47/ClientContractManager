using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace ClientContractManager.Test
{
    public class ApiIntegrationTests
    {
        private readonly HttpClient _httpClient;

        public ApiIntegrationTests()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7081/")
            };
        }

        [Fact]
        public async Task GetContracts_ShouldReturnOk_AndJsonData()
        {
            // Arrange

            // Act
            var response = await _httpClient.GetAsync("api/Contracts");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            string json = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(json));
            Assert.Contains("contractId", json);
        }

        [Fact]
        public async Task GetContracts_WithStatusFilter_ShouldReturnOk()
        {
            // Arrange

            // Act
            var response = await _httpClient.GetAsync("api/Contracts?status=Active");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            string json = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(json));
        }

        [Fact]
        public async Task GetCurrencyRate_ShouldReturnOk_AndExchangeRate()
        {
            // Arrange

            // Act
            var response = await _httpClient.GetAsync("api/Currency/usd-to-zar-rate");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            string json = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(json));
            Assert.Contains("exchangeRate", json);
        }

        [Fact]
        public async Task ConvertUsdToZar_ShouldReturnOk_AndZarAmount()
        {
            // Arrange

            // Act
            var response = await _httpClient.GetAsync("api/Currency/convert-usd-to-zar?usdAmount=100");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            string json = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(json));
            Assert.Contains("zarAmount", json);
        }

        [Fact]
        public async Task PatchContractStatus_WithoutToken_ShouldReturnUnauthorized()
        {
            // Arrange
            var updateBody = new
            {
                status = "Active"
            };

            // Act
            var response = await _httpClient.PatchAsJsonAsync("api/Contracts/5/status", updateBody);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ShouldReturnOk_AndToken()
        {
            // Arrange
            var loginBody = new
            {
                username = "admin",
                password = "password123"
            };

            // Act
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginBody);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            string json = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(json));
            Assert.Contains("token", json);
        }
    }
}