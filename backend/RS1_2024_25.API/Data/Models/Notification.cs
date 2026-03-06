using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Notification : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(AppUser))]
    public int UserId { get; set; }
    public AppUser? AppUser { get; set; }

    [ForeignKey(nameof(Event))]
    public int? EventId { get; set; }
    public Event? Event { get; set; }

    [Required]
    [MaxLength(500)]
    public string Content { get; set; }

    [Required]
    public bool IsRead { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}