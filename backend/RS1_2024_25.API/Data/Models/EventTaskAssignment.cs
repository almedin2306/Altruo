using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class EventTaskAssignment : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(Task))]
    public int TaskId { get; set; }
    public MyTask? Task { get; set; }

    [ForeignKey(nameof(Volunteer))]
    public int VolunteerId { get; set; }
    public AppUser? Volunteer { get; set; }

    [Required]
    public DateTime AssignedAt { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // "assigned", "in_progress", "completed" (za dodjele); derivirani task status koristi i "notassigned"
}