using ClientContractManager.Api.DTOs;

namespace ClientContractManager.Api.Services
{
    public interface IContractService
    {
        Task<List<ContractDto>> GetContractsAsync(string? status, DateTime? startDate, DateTime? endDate);

        Task<ContractDto?> GetContractByIdAsync(int id);

        Task<ContractDto> CreateContractAsync(CreateContractDto createContractDto);

        Task<bool> UpdateContractStatusAsync(int id, string status);
    }
}

