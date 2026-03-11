using System.ComponentModel.DataAnnotations;

namespace OnlinePetAdoption.Models.ViewModels;

public class AdoptionRequestViewModel
{
    public int RequestId { get; set; }

    public int PetId { get; set; }
    public string? PetName { get; set; }
    public string? PetImage { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LivingSituation { get; set; } = string.Empty;

    [Display(Name = "Previous pet experience")]
    public bool HasPreviousPetExperience { get; set; }

    [StringLength(500)]
    public string? ReasonForAdoption { get; set; }

    public string Status { get; set; } = "Pending";
    public DateTime RequestDate { get; set; }
}
