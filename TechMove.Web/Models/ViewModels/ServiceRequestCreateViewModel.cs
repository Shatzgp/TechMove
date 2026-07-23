using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TechMove.Web.Models.ViewModels;

public class ServiceRequestCreateViewModel
{
    [Required]
    [Display(Name = "Contract")]
    public int ContractId { get; set; }

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 100000000)]
    [Display(Name = "Cost (USD)")]
    public decimal CostUsd { get; set; }

    public List<SelectListItem> AvailableContracts { get; set; } = new();
}
