using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Event : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string Location { get; set; }

    // ── NEW: Coordinates from map ──
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [ForeignKey(nameof(Organizer))]
    public int OrganizerId { get; set; }
    public Organizer? Organizer { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // "active", "completed", "cancelled"

    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    public Category? EventCategory { get; set; }

    public List<MyTask>? Tasks { get; set; }
    public List<EventLocation>? EventLocations { get; set; }

    public byte[]? Image { get; set; }
}