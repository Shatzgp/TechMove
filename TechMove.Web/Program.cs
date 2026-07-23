using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// EF Core / SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Business logic services
builder.Services.AddScoped<IContractWorkflowService, ContractWorkflowService>();

// HttpClient for the external currency exchange API (Requirement 3)
builder.Services.AddHttpClient<ICurrencyExchangeService, CurrencyExchangeService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Exposed for WebApplicationFactory-based integration tests, if ever needed.
public partial class Program { }
