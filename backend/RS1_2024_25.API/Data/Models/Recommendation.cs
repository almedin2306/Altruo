using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Recommendation : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(Volunteer))]
    public int VolunteerId { get; set; }
    public AppUser? Volunteer { get; set; }

    [ForeignKey(nameof(Organizer))]
    public int OrganizerId { get; set; }
    public Organizer? Organizer { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}