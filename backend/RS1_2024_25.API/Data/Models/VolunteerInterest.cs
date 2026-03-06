using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class VolunteerInterest : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(AppUser))]
    public int UserId { get; set; }
    public AppUser? AppUser { get; set; }

    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    public Category? EventCategory { get; set; }
}