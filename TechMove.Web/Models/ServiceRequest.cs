using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Web.Models;

public class ServiceRequest
{
    public int Id { get; set; }

    [Required]
    public int ContractId { get; set; }
    public Contract? Contract { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    // The user-entered dollar amount (this is what the requirement calls "the dollar amount the user types").
    [Required]
    [Range(0.01, 100000000)]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Cost (USD)")]
    public decimal CostUsd { get; set; }

    // The USD -> ZAR rate at the time the request was created (captured from the external API).
    [Column(TypeName = "decimal(18,6)")]
    [Display(Name = "Exchange Rate (USD to ZAR)")]
    public decimal ExchangeRateUsdToZar { get; set; }

    // Auto-calculated: CostUsd * ExchangeRateUsdToZar. This is "the local cost" the requirement asks to save.
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Cost (ZAR)")]
    public decimal CostZar { get; set; }

    [Required]
    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;

    [Display(Name = "Created On")]
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
