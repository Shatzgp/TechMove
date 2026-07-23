using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMove.Web.Models;

public class Contract
{
    public int Id { get; set; }

    [Required]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    [Required]
    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required]
    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required, StringLength(100)]
    [Display(Name = "Service Level")]
    public string ServiceLevel { get; set; } = string.Empty;

    // File handling: the "Signed Agreement" PDF, stored on the (simulated) file server.
    // We store the generated on-disk file name and keep the user's original file name for display.
    [Display(Name = "Signed Agreement")]
    public string? SignedAgreementStoredFileName { get; set; }

    [Display(Name = "Original File Name")]
    public string? SignedAgreementOriginalFileName { get; set; }

    [NotMapped]
    public bool HasSignedAgreement => !string.IsNullOrEmpty(SignedAgreementStoredFileName);

    public List<ServiceRequest> ServiceRequests { get; set; } = new();
}
