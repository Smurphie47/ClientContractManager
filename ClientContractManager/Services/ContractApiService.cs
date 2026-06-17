using ClientContractManager.DTOs;
using System.Net.Http.Json;

namespace ClientContractManager.Services
{
    public class ContractApiService : IContractApiService
    {
        private readonly HttpClient _httpClient;

        public ContractApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ContractDto>> GetContractsAsync(string? status, DateTime? startDate, DateTime? endDate)
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(status))
            {
                queryParams.Add($"status={Uri.EscapeDataString(status)}");
            }

            if (startDate.HasValue)
            {
                queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
            }

            if (endDate.HasValue)
            {
                queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
            }

            string url = "api/Contracts";

            if (queryParams.Any())
            {
                url += "?" + string.Join("&", queryParams);
            }

            var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>(url);

            return contracts ?? new List<ContractDto>();
        }

        public async Task<ContractDto?> GetContractByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ContractDto>($"api/Contracts/{id}");
        }

        public async Task<ContractDto?> CreateContractAsync(CreateContractDto createContractDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Contracts", createContractDto);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<ContractDto>();
        }

        public async Task<bool> UpdateContractStatusAsync(int id, string status)
        {
            var updateDto = new UpdateContractStatusDto
            {
                Status = status
            };

            var response = await _httpClient.PatchAsJsonAsync($"api/Contracts/{id}/status", updateDto);

            return response.IsSuccessStatusCode;
        }
    }
}