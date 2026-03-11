using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlinePetAdoption.Models;

public class Favorite
{
    [Key]
    public int FavoriteId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    [Required]
    public int PetId { get; set; }

    [ForeignKey("PetId")]
    public virtual Pet? Pet { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
