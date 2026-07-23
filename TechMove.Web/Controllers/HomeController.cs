using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;

namespace TechMove.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ClientCount = await _context.Clients.CountAsync();
        ViewBag.ContractCount = await _context.Contracts.CountAsync();
        ViewBag.ServiceRequestCount = await _context.ServiceRequests.CountAsync();
        return View();
    }

    public IActionResult Error() => View();
}
