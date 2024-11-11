using RS1_2024_25.API.Helper;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class MyTask : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; } // Foreign Key reference to Event
    public Event? Event { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public int RequiredVolunteers { get; set; }

    // List of assigned volunteers (FK to Users table)
    public List<User>? AssignedVolunteers { get; set; }
}
