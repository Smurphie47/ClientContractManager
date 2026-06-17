using ClientContractManager.Api.DTOs;
using ClientContractManager.Api.Models;
using ClientContractManager.Api.Repositories;

namespace ClientContractManager.Api.Services
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepository;

        public ContractService(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<List<ContractDto>> GetContractsAsync(string? status, DateTime? startDate, DateTime? endDate)
        {
            var contracts = await _contractRepository.GetContractsAsync(status, startDate, endDate);

            return contracts.Select(c => new ContractDto
            {
                ContractId = c.ContractId,
                ClientId = c.ClientId,
                ClientName = c.Client != null ? c.Client.Name : string.Empty,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                ServiceLevel = c.ServiceLevel,
                SignedAgreementFileName = c.SignedAgreementFileName
            }).ToList();
        }

        public async Task<ContractDto?> GetContractByIdAsync(int id)
        {
            var contract = await _contractRepository.GetContractByIdAsync(id);

            if (contract == null)
            {
                return null;
            }

            return new ContractDto
            {
                ContractId = contract.ContractId,
                ClientId = contract.ClientId,
                ClientName = contract.Client != null ? contract.Client.Name : string.Empty,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                SignedAgreementFileName = contract.SignedAgreementFileName
            };
        }

        public async Task<ContractDto> CreateContractAsync(CreateContractDto createContractDto)
        {
            var contract = new Contract
            {
                ClientId = createContractDto.ClientId,
                StartDate = createContractDto.StartDate,
                EndDate = createContractDto.EndDate,
                Status = createContractDto.Status,
                ServiceLevel = createContractDto.ServiceLevel,
                SignedAgreementFileName = createContractDto.SignedAgreementFileName
            };

            var createdContract = await _contractRepository.CreateContractAsync(contract);

            return new ContractDto
            {
                ContractId = createdContract.ContractId,
                ClientId = createdContract.ClientId,
                ClientName = createdContract.Client != null ? createdContract.Client.Name : string.Empty,
                StartDate = createdContract.StartDate,
                EndDate = createdContract.EndDate,
                Status = createdContract.Status,
                ServiceLevel = createdContract.ServiceLevel,
                SignedAgreementFileName = createdContract.SignedAgreementFileName
            };
        }

        public async Task<bool> UpdateContractStatusAsync(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return false;
            }

            var allowedStatuses = new List<string>
            {
                "Draft",
                "Active",
                "On Hold",
                "Expired"
            };

            if (!allowedStatuses.Contains(status))
            {
                return false;
            }

            return await _contractRepository.UpdateContractStatusAsync(id, status);
        }
    }
}