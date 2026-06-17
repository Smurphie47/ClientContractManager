using ClientContractManager.DTOs;

namespace ClientContractManager.Services
{
    public interface IContractApiService
    {
        Task<List<ContractDto>> GetContractsAsync(string? status, DateTime? startDate, DateTime? endDate);

        Task<ContractDto?> GetContractByIdAsync(int id);

        Task<ContractDto?> CreateContractAsync(CreateContractDto createContractDto);

        Task<bool> UpdateContractStatusAsync(int id, string status);
    }
}
