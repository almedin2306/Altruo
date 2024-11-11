using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.Data.Models;

public class Category : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } // "Ecology", "Education"

    [MaxLength(500)]
    public string? Description { get; set; } 
}
