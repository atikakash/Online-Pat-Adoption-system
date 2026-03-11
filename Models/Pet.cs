using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlinePetAdoption.Models;

public class Pet
{
    [Key]
    public int PetId { get; set; }

    [Required]
    [StringLength(100)]
    public string PetName { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    [StringLength(50)]
    public string? Breed { get; set; }

    public int Age { get; set; }

    [Required]
    [StringLength(10)]
    public string Gender { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(200)]
    public string? ImagePath { get; set; }

    public string? AdditionalImages { get; set; }

    [StringLength(50)]
    public string? VaccinationStatus { get; set; }

    [StringLength(100)]
    public string? Location { get; set; }

    [StringLength(50)]
    public string? OwnerContact { get; set; }

    public string? OwnerId { get; set; }

    [ForeignKey("OwnerId")]
    public virtual ApplicationUser? Owner { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Available";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
