using ClientContractManager.Data;
using ClientContractManager.DTOs;
using ClientContractManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClientContractManager.Controllers
{
    public class ContractsController : Controller
    {
        private readonly IContractApiService _contractApiService;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ContractsController(
            IContractApiService contractApiService,
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment)
        {
            _contractApiService = contractApiService;
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Contracts
        public async Task<IActionResult> Index(string? status, DateTime? startDate, DateTime? endDate)
        {
            var contracts = await _contractApiService.GetContractsAsync(status, startDate, endDate);

            ViewData["CurrentStatus"] = status;
            ViewData["CurrentStartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["CurrentEndDate"] = endDate?.ToString("yyyy-MM-dd");

            return View(contracts);
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractApiService.GetContractByIdAsync(id.Value);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // GET: Contracts/Create
        public async Task<IActionResult> Create()
        {
            var clients = await _context.Clients.ToListAsync();
            ViewBag.ClientId = new SelectList(clients, "ClientId", "Name");

            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateContractDto createContractDto, IFormFile? signedAgreementFile)
        {
            if (!ModelState.IsValid)
            {
                var clients = await _context.Clients.ToListAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", createContractDto.ClientId);

                return View(createContractDto);
            }

            if (signedAgreementFile != null && signedAgreementFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "signed-agreements");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string originalFileName = Path.GetFileName(signedAgreementFile.FileName);
                string uniqueFileName = $"{Guid.NewGuid()}_{originalFileName}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await signedAgreementFile.CopyToAsync(fileStream);
                }

                createContractDto.SignedAgreementFileName = uniqueFileName;
            }

            var createdContract = await _contractApiService.CreateContractAsync(createContractDto);

            if (createdContract == null)
            {
                ModelState.AddModelError("", "The contract could not be created through the API. Please try again.");

                var clients = await _context.Clients.ToListAsync();
                ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", createContractDto.ClientId);

                return View(createContractDto);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractApiService.GetContractByIdAsync(id.Value);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContractDto contract)
        {
            if (id != contract.ContractId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool updated = await _contractApiService.UpdateContractStatusAsync(id, contract.Status);

                if (!updated)
                {
                    ModelState.AddModelError("", "The contract status could not be updated through the API.");
                    return View(contract);
                }

                return RedirectToAction(nameof(Index));
            }

            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractApiService.GetContractByIdAsync(id.Value);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            TempData["Message"] = "Delete through API will be added later if required.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Contracts/DownloadAgreement/5
        public async Task<IActionResult> DownloadAgreement(int id)
        {
            var contract = await _contractApiService.GetContractByIdAsync(id);

            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementFileName))
            {
                return NotFound();
            }

            string filePath = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "signed-agreements",
                contract.SignedAgreementFileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(fileBytes, "application/pdf", contract.SignedAgreementFileName);
        }
    }
}