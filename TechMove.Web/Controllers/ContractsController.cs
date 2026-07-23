using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Models.ViewModels;
using TechMove.Web.Services;

namespace TechMove.Web.Controllers;

public class ContractsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    // "Simulated" file server: a folder under wwwroot. In a real deployment this
    // could point at a network share or blob storage without changing the controller logic.
    private const string UploadsFolder = "uploads/contracts";

    public ContractsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // GET: Contracts  (also handles Search/Filter via query string, Requirement 2)
    public async Task<IActionResult> Index(DateTime? startDateFrom, DateTime? startDateTo, ContractStatus? status)
    {
        var query = _context.Contracts.Include(c => c.Client).AsNoTracking().AsQueryable();

        // LINQ-based filtering by date range and status.
        if (startDateFrom.HasValue)
            query = query.Where(c => c.StartDate >= startDateFrom.Value);

        if (startDateTo.HasValue)
            query = query.Where(c => c.StartDate <= startDateTo.Value);

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        var results = await query.OrderByDescending(c => c.StartDate).ToListAsync();

        var viewModel = new ContractFilterViewModel
        {
            StartDateFrom = startDateFrom,
            StartDateTo = startDateTo,
            Status = status,
            Results = results
        };

        return View(viewModel);
    }

    // GET: Contracts/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var contract = await _context.Contracts
            .Include(c => c.Client)
            .Include(c => c.ServiceRequests)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();
        return View(contract);
    }

    // GET: Contracts/Create
    public IActionResult Create()
    {
        ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name");
        return View();
    }

    // POST: Contracts/Create  (Requirement 1: PDF upload for Signed Agreement)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ClientId,StartDate,EndDate,Status,ServiceLevel")] Contract contract,
        IFormFile? signedAgreement)
    {
        if (contract.EndDate < contract.StartDate)
            ModelState.AddModelError(nameof(contract.EndDate), "End date cannot be before the start date.");

        if (!ModelState.IsValid)
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
            return View(contract);
        }

        if (signedAgreement is not null)
        {
            try
            {
                await SaveSignedAgreementAsync(contract, signedAgreement);
            }
            catch (InvalidFileTypeException ex)
            {
                ModelState.AddModelError(nameof(signedAgreement), ex.Message);
                ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
                return View(contract);
            }
        }

        _context.Add(contract);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Contracts/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var contract = await _context.Contracts.FindAsync(id);
        if (contract is null) return NotFound();

        ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
        return View(contract);
    }

    // POST: Contracts/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,ClientId,StartDate,EndDate,Status,ServiceLevel,SignedAgreementStoredFileName,SignedAgreementOriginalFileName")] Contract contract,
        IFormFile? signedAgreement)
    {
        if (id != contract.Id) return NotFound();

        if (contract.EndDate < contract.StartDate)
            ModelState.AddModelError(nameof(contract.EndDate), "End date cannot be before the start date.");

        if (!ModelState.IsValid)
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
            return View(contract);
        }

        if (signedAgreement is not null)
        {
            try
            {
                await SaveSignedAgreementAsync(contract, signedAgreement);
            }
            catch (InvalidFileTypeException ex)
            {
                ModelState.AddModelError(nameof(signedAgreement), ex.Message);
                ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Name", contract.ClientId);
                return View(contract);
            }
        }

        try
        {
            _context.Update(contract);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Contracts.AnyAsync(c => c.Id == id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Contracts/DownloadAgreement/5  -- serves the uploaded PDF back to the UI
    public async Task<IActionResult> DownloadAgreement(int id)
    {
        var contract = await _context.Contracts.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null || !contract.HasSignedAgreement)
            return NotFound();

        var filePath = Path.Combine(_environment.WebRootPath, UploadsFolder, contract.SignedAgreementStoredFileName!);

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
        var downloadName = contract.SignedAgreementOriginalFileName ?? "signed-agreement.pdf";
        return File(bytes, "application/pdf", downloadName);
    }

    // GET: Contracts/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var contract = await _context.Contracts
            .Include(c => c.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract is null) return NotFound();
        return View(contract);
    }

    // POST: Contracts/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var contract = await _context.Contracts.FindAsync(id);
        if (contract is not null)
        {
            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task SaveSignedAgreementAsync(Contract contract, IFormFile signedAgreement)
    {
        // Business-rule validation (unit tested separately via FileValidator).
        FileValidator.ValidatePdf(signedAgreement.FileName, signedAgreement.ContentType);

        var uploadsPath = Path.Combine(_environment.WebRootPath, UploadsFolder);
        Directory.CreateDirectory(uploadsPath);

        var storedFileName = $"{Guid.NewGuid()}.pdf";
        var fullPath = Path.Combine(uploadsPath, storedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await signedAgreement.CopyToAsync(stream);
        }

        contract.SignedAgreementStoredFileName = storedFileName;
        contract.SignedAgreementOriginalFileName = signedAgreement.FileName;
    }
}
