using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class UserRating : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } 

    [ForeignKey(nameof(User))]
    public int VolunteerId { get; set; } 
    public User? Volunteer { get; set; }

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; } 
    public Event? Event { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; } // Numeric rating (1 to 5)

    [MaxLength(500)]
    public string? Comment { get; set; } // Comment for the rating

    [Required]
    public DateTime RatedAt { get; set; }
}
