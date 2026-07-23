using System.ComponentModel.DataAnnotations;

namespace TechMove.Web.Models;

public class Client
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Client Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(250)]
    [Display(Name = "Contact Details")]
    public string ContactDetails { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Region { get; set; } = string.Empty;

    public List<Contract> Contracts { get; set; } = new();
}
