using System.ComponentModel.DataAnnotations;

namespace OnlinePetAdoption.Models;

public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(50)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [StringLength(50)]
    public string? Icon { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
