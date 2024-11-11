using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class VerificationRequest : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(Organizer))]
    public int OrganizerId { get; set; } 
    public Organizer? Organizer { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // "pending", "approved", "rejected"

    [Required]
    public DateTime SubmittedAt { get; set; } 

    public DateTime? ReviewedAt { get; set; }
}
