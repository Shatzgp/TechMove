using TechMove.Web.Models;

namespace TechMove.Web.Models.ViewModels;

public class ContractFilterViewModel
{
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public ContractStatus? Status { get; set; }

    public List<Contract> Results { get; set; } = new();
}
