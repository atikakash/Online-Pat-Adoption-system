using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlinePetAdoption.Models.ViewModels;

public class PetViewModel
{
    public int PetId { get; set; }

    [Required]
    [StringLength(100)]
    public string PetName { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    public SelectList? Categories { get; set; }

    [StringLength(50)]
    public string? Breed { get; set; }

    [Required]
    public int Age { get; set; }

    [Required]
    [StringLength(10)]
    public string Gender { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public IFormFile? Image { get; set; }

    public string? ExistingImagePath { get; set; }

    [StringLength(50)]
    public string? VaccinationStatus { get; set; }

    [StringLength(100)]
    public string? Location { get; set; }

    [StringLength(50)]
    public string? OwnerContact { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Available";
}
