using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class Achievement : IMyBaseEntity
{
    [Key]
    public int ID { get; set; }

    [ForeignKey(nameof(AppUser))]
    public int UserId { get; set; }
    public AppUser? AppUser { get; set; }

    [Required]
    public int TotalHours { get; set; }

    [Required]
    public DateTime LastUpdated { get; set; }
}