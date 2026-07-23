using TechMove.Web.Models;
using TechMove.Web.Services;
using Xunit;

namespace TechMove.Tests;

public class ContractWorkflowTests
{
    private readonly IContractWorkflowService _workflowService = new ContractWorkflowService();

    [Theory]
    [InlineData(ContractStatus.Expired, false)]
    [InlineData(ContractStatus.OnHold, false)]
    [InlineData(ContractStatus.Active, true)]
    [InlineData(ContractStatus.Draft, true)]
    public void CanCreateServiceRequest_RespectsContractStatus(ContractStatus status, bool expectedAllowed)
    {
        var contract = new Contract { Status = status };

        var allowed = _workflowService.CanCreateServiceRequest(contract);

        Assert.Equal(expectedAllowed, allowed);
    }

    [Fact]
    public void CanCreateServiceRequest_NullContract_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _workflowService.CanCreateServiceRequest(null!));
    }
}
