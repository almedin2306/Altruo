using RS1_2024_25.API.Helper;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models;

public class EventLocation : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } 

    [ForeignKey(nameof(Event))]
    public int EventId { get; set; } 
    public Event? Event { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } 

    [Required]
    [MaxLength(200)]
    public string Address { get; set; } 

    [Required]
    public double Latitude { get; set; } 

    [Required]
    public double Longitude { get; set; } 

    [MaxLength(500)]
    public string? Description { get; set; } 
}
