using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Notification : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(User))]
    public int UserId { get; set; } // Foreign Key reference to User
    public User? User { get; set; }

    [ForeignKey(nameof(Event))]
    public int? EventId { get; set; } // Foreign Key reference to Event (optional)
    public Event? Event { get; set; }

    [Required]
    [MaxLength(500)]
    public string Content { get; set; } // Content of the notification

    [Required]
    public bool IsRead { get; set; } // True if the notification has been read

    [Required]
    public DateTime CreatedAt { get; set; } // Date when the notification was created
}
