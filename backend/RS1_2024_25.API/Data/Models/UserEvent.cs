using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class UserEvent : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(AppUser))]
    public int UserId { get; set; }
    public AppUser? AppUser { get; set; }

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; }
    public Event? Event { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // "signed_up", "cancelled", "assigned"

    public bool IsPresent { get; set; } = false;
}