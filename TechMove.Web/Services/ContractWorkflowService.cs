using TechMove.Web.Models;

namespace TechMove.Web.Services;

public interface IContractWorkflowService
{
    /// <summary>
    /// Returns true if a new ServiceRequest may be created against this contract.
    /// Requirement: a ServiceRequest cannot be created if the parent Contract is
    /// "Expired" or "On Hold".
    /// </summary>
    bool CanCreateServiceRequest(Contract contract);
}

public class ContractWorkflowService : IContractWorkflowService
{
    private static readonly ContractStatus[] BlockedStatuses =
    {
        ContractStatus.Expired,
        ContractStatus.OnHold
    };

    public bool CanCreateServiceRequest(Contract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return !BlockedStatuses.Contains(contract.Status);
    }
}
