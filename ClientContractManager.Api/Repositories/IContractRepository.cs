using ClientContractManager.Api.Models;

namespace ClientContractManager.Api.Repositories
{
    public interface IContractRepository
    {
        Task<List<Contract>> GetContractsAsync(string? status, DateTime? startDate, DateTime? endDate);

        Task<Contract?> GetContractByIdAsync(int id);

        Task<Contract> CreateContractAsync(Contract contract);

        Task<bool> UpdateContractStatusAsync(int id, string status);

        Task<bool> ContractExistsAsync(int id);
    }
}
