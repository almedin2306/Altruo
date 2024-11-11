using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Recommendation : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(Volunteer))]
    public int VolunteerId { get; set; } // Foreign Key reference to User (Volunteer)
    public User? Volunteer { get; set; }

    [ForeignKey(nameof(Organizer))]
    public int OrganizerId { get; set; } // Foreign Key reference to Organizer
    public Organizer? Organizer { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Content { get; set; } // Content of the recommendation

    [Required]
    public DateTime CreatedAt { get; set; } // Date when the recommendation was created
}
