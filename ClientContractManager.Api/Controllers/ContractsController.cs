using ClientContractManager.Api.DTOs;
using ClientContractManager.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientContractManager.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _contractService;

        public ContractsController(IContractService contractService)
        {
            _contractService = contractService;
        }

        // GET: api/contracts
        // GET: api/contracts?status=Active
        // GET: api/contracts?status=Active&startDate=2026-01-01&endDate=2026-12-31
        [HttpGet]
        public async Task<ActionResult<List<ContractDto>>> GetContracts(
            [FromQuery] string? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var contracts = await _contractService.GetContractsAsync(status, startDate, endDate);

            return Ok(contracts);
        }

        // GET: api/contracts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ContractDto>> GetContractById(int id)
        {
            var contract = await _contractService.GetContractByIdAsync(id);

            if (contract == null)
            {
                return NotFound(new
                {
                    Message = $"Contract with ID {id} was not found."
                });
            }

            return Ok(contract);
        }

        // POST: api/contracts
        [HttpPost]
        public async Task<ActionResult<ContractDto>> CreateContract(CreateContractDto createContractDto)
        {
            var createdContract = await _contractService.CreateContractAsync(createContractDto);

            return CreatedAtAction(
                nameof(GetContractById),
                new { id = createdContract.ContractId },
                createdContract);
        }

        // PATCH: api/contracts/5/status
        // This endpoint is protected with JWT authentication.
        [Authorize]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateContractStatus(int id, UpdateContractStatusDto updateContractStatusDto)
        {
            var updated = await _contractService.UpdateContractStatusAsync(id, updateContractStatusDto.Status);

            if (!updated)
            {
                return BadRequest(new
                {
                    Message = "Contract status could not be updated. Check that the contract exists and the status is valid."
                });
            }

            return NoContent();
        }
    }
}