using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class UserEvent : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(User))]
    public int UserId { get; set; } // Foreign Key reference to User
    public User? User { get; set; }

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; } // Foreign Key reference to Event
    public Event? Event { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // e.g., "signed_up", "cancelled", "assigned"
}
