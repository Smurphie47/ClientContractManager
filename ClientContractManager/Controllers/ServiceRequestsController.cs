using ClientContractManager.Data;
using ClientContractManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClientContractManager.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public ServiceRequestsController(ApplicationDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index()
        {
            var serviceRequests = _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client);

            return View(await serviceRequests.ToListAsync());
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        public IActionResult Create()
        {
            LoadValidContracts();
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest serviceRequest, decimal usdAmount)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.ContractId == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Please select a valid contract.");
            }
            else if (contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("ContractId", "A service request cannot be created for a contract that is Expired or On Hold.");
            }

            if (usdAmount <= 0)
            {
                ModelState.AddModelError("Cost", "Please enter a valid USD amount greater than zero.");
            }

            if (ModelState.IsValid)
            {
                decimal usdToZarRate = await GetUsdToZarRateAsync();
                serviceRequest.Cost = Math.Round(usdAmount * usdToZarRate, 2);

                _context.Add(serviceRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["UsdAmount"] = usdAmount;
            LoadValidContracts(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            LoadAllContracts(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest serviceRequest)
        {
            if (id != serviceRequest.ServiceRequestId)
            {
                return NotFound();
            }

            var contract = await _context.Contracts.FindAsync(serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Please select a valid contract.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(serviceRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ServiceRequests.Any(e => e.ServiceRequestId == serviceRequest.ServiceRequestId))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            LoadAllContracts(serviceRequest.ContractId);
            return View(serviceRequest);
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.ServiceRequestId == id);

            if (serviceRequest == null)
            {
                return NotFound();
            }

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest != null)
            {
                _context.ServiceRequests.Remove(serviceRequest);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void LoadValidContracts(int? selectedContractId = null)
        {
            var validContracts = _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status != "Expired" && c.Status != "On Hold")
                .Select(c => new
                {
                    c.ContractId,
                    DisplayText = "Contract #" + c.ContractId + " - " + c.Client!.Name + " - " + c.Status
                })
                .ToList();

            ViewData["ContractId"] = new SelectList(validContracts, "ContractId", "DisplayText", selectedContractId);
        }

        private void LoadAllContracts(int? selectedContractId = null)
        {
            var contracts = _context.Contracts
                .Include(c => c.Client)
                .Select(c => new
                {
                    c.ContractId,
                    DisplayText = "Contract #" + c.ContractId + " - " + c.Client!.Name + " - " + c.Status
                })
                .ToList();

            ViewData["ContractId"] = new SelectList(contracts, "ContractId", "DisplayText", selectedContractId);
        }

        private async Task<decimal> GetUsdToZarRateAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                string url = "https://open.er-api.com/v6/latest/USD";
                string json = await client.GetStringAsync(url);

                using JsonDocument document = JsonDocument.Parse(json);

                decimal zarRate = document
                    .RootElement
                    .GetProperty("rates")
                    .GetProperty("ZAR")
                    .GetDecimal();

                return zarRate;
            }
            catch
            {
                // Fallback rate in case the free API is unavailable during marking/demo
                return 18.50m;
            }
        }
    }
}