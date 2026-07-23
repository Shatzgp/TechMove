using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Models.ViewModels;
using TechMove.Web.Services;

namespace TechMove.Web.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ICurrencyExchangeService _currencyExchangeService;
    private readonly IContractWorkflowService _workflowService;

    public ServiceRequestsController(
        ApplicationDbContext context,
        ICurrencyExchangeService currencyExchangeService,
        IContractWorkflowService workflowService)
    {
        _context = context;
        _currencyExchangeService = currencyExchangeService;
        _workflowService = workflowService;
    }

    // GET: ServiceRequests
    public async Task<IActionResult> Index()
    {
        var requests = await _context.ServiceRequests
            .Include(sr => sr.Contract)
            .ThenInclude(c => c!.Client)
            .AsNoTracking()
            .OrderByDescending(sr => sr.CreatedOn)
            .ToListAsync();

        return View(requests);
    }

    // GET: ServiceRequests/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var request = await _context.ServiceRequests
            .Include(sr => sr.Contract)
            .ThenInclude(c => c!.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(sr => sr.Id == id);

        if (request is null) return NotFound();
        return View(request);
    }

    // GET: ServiceRequests/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = new ServiceRequestCreateViewModel
        {
            AvailableContracts = await BuildEligibleContractsListAsync()
        };
        return View(viewModel);
    }

    // POST: ServiceRequests/Create
    // Requirement 2 (workflow): block creation if the parent Contract is Expired or On Hold.
    // Requirement 3 (external API): fetch the live USD->ZAR rate and auto-calculate the local cost.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestCreateViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            viewModel.AvailableContracts = await BuildEligibleContractsListAsync();
            return View(viewModel);
        }

        var contract = await _context.Contracts.FindAsync(viewModel.ContractId);
        if (contract is null)
        {
            ModelState.AddModelError(nameof(viewModel.ContractId), "Selected contract was not found.");
            viewModel.AvailableContracts = await BuildEligibleContractsListAsync();
            return View(viewModel);
        }

        if (!_workflowService.CanCreateServiceRequest(contract))
        {
            ModelState.AddModelError(string.Empty,
                $"A Service Request cannot be created because contract status is '{contract.Status}'. " +
                "Only contracts that are not Expired or On Hold are eligible.");
            viewModel.AvailableContracts = await BuildEligibleContractsListAsync();
            return View(viewModel);
        }

        decimal rate;
        try
        {
            rate = await _currencyExchangeService.GetUsdToZarRateAsync();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            viewModel.AvailableContracts = await BuildEligibleContractsListAsync();
            return View(viewModel);
        }

        var costZar = CurrencyCalculator.ConvertUsdToZar(viewModel.CostUsd, rate);

        var serviceRequest = new ServiceRequest
        {
            ContractId = viewModel.ContractId,
            Description = viewModel.Description,
            CostUsd = viewModel.CostUsd,
            ExchangeRateUsdToZar = rate,
            CostZar = costZar,
            Status = ServiceRequestStatus.Pending,
            CreatedOn = DateTime.UtcNow
        };

        _context.Add(serviceRequest);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = serviceRequest.Id });
    }

    // GET: ServiceRequests/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var request = await _context.ServiceRequests.FindAsync(id);
        if (request is null) return NotFound();
        return View(request);
    }

    // POST: ServiceRequests/Edit/5  (status updates only — cost fields stay as originally calculated)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Description,Status")] ServiceRequest formRequest)
    {
        if (id != formRequest.Id) return NotFound();
        if (!ModelState.IsValid) return View(formRequest);

        var request = await _context.ServiceRequests.FindAsync(id);
        if (request is null) return NotFound();

        request.Description = formRequest.Description;
        request.Status = formRequest.Status;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: ServiceRequests/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var request = await _context.ServiceRequests
            .Include(sr => sr.Contract)
            .AsNoTracking()
            .FirstOrDefaultAsync(sr => sr.Id == id);

        if (request is null) return NotFound();
        return View(request);
    }

    // POST: ServiceRequests/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request is not null)
        {
            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> BuildEligibleContractsListAsync()
    {
        var contracts = await _context.Contracts
            .Include(c => c.Client)
            .AsNoTracking()
            .OrderBy(c => c.Client!.Name)
            .ToListAsync();

        return contracts.Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
        {
            Value = c.Id.ToString(),
            Text = $"{c.Client!.Name} — {c.ServiceLevel} ({c.Status})",
            // Disable ineligible contracts in the dropdown itself, as a UX nicety;
            // the real enforcement happens server-side in the POST action above.
            Disabled = c.Status == ContractStatus.Expired || c.Status == ContractStatus.OnHold
        }).ToList();
    }
}
