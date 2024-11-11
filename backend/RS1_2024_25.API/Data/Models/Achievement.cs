using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Achievement : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [ForeignKey(nameof(User))]
    public int UserId { get; set; } // Foreign Key reference to User
    public User? User { get; set; }

    [Required]
    public int TotalHours { get; set; } // Total hours of volunteer work

    [Required]
    public DateTime LastUpdated { get; set; } // Date of last update
}
