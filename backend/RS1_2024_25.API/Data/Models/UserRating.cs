using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class UserRating : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(Volunteer))]
    public int VolunteerId { get; set; }
    public AppUser? Volunteer { get; set; }

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; }
    public Event? Event { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    [Required]
    public DateTime RatedAt { get; set; }
}