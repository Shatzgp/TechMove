using Microsoft.EntityFrameworkCore;
using TechMove.Web.Data;
using TechMove.Web.Models;
using Xunit;

namespace TechMove.Tests;

public class ContractFilterTests
{
    private static ApplicationDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new ApplicationDbContext(options);

        var client = new Client { Id = 1, Name = "Acme Corp", ContactDetails = "acme@example.com", Region = "Gauteng" };
        context.Clients.Add(client);

        context.Contracts.AddRange(
            new Contract { Id = 1, ClientId = 1, Status = ContractStatus.Active, StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), ServiceLevel = "Gold" },
            new Contract { Id = 2, ClientId = 1, Status = ContractStatus.Expired, StartDate = new DateTime(2024, 1, 1), EndDate = new DateTime(2024, 12, 31), ServiceLevel = "Silver" },
            new Contract { Id = 3, ClientId = 1, Status = ContractStatus.Active, StartDate = new DateTime(2025, 6, 1), EndDate = new DateTime(2026, 6, 1), ServiceLevel = "Bronze" }
        );

        context.SaveChanges();
        return context;
    }

    [Fact]
    public void FilterByStatus_ReturnsOnlyMatchingContracts()
    {
        using var context = CreateContext(nameof(FilterByStatus_ReturnsOnlyMatchingContracts));

        var results = context.Contracts.Where(c => c.Status == ContractStatus.Active).ToList();

        Assert.Equal(2, results.Count);
        Assert.All(results, c => Assert.Equal(ContractStatus.Active, c.Status));
    }

    [Fact]
    public void FilterByDateRange_ReturnsOnlyContractsStartingWithinRange()
    {
        using var context = CreateContext(nameof(FilterByDateRange_ReturnsOnlyContractsStartingWithinRange));

        var from = new DateTime(2025, 1, 1);
        var to = new DateTime(2025, 12, 31);

        var results = context.Contracts
            .Where(c => c.StartDate >= from && c.StartDate <= to)
            .ToList();

        var single = Assert.Single(results);
        Assert.Equal(3, single.Id);
    }
}
