using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlinePetAdoption.Models;

public class AdoptionRequest
{
    [Key]
    public int RequestId { get; set; }

    [Required]
    public int PetId { get; set; }

    [ForeignKey("PetId")]
    public virtual Pet? Pet { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LivingSituation { get; set; } = string.Empty;

    public bool HasPreviousPetExperience { get; set; }

    [StringLength(500)]
    public string? ReasonForAdoption { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public DateTime RequestDate { get; set; } = DateTime.Now;

    public DateTime? ResponseDate { get; set; }

    [StringLength(500)]
    public string? AdminNotes { get; set; }
}
