using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class VolunteerInterest : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(User))]
    public int UserId { get; set; } // Foreign Key reference to User (Volunteer)
    public User? User { get; set; }

    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; } // Foreign Key reference to EventCategory
    public Category? EventCategory { get; set; }
}
