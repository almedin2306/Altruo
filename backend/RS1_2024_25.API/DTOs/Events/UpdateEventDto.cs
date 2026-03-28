using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.DTOs.Events;

public class UpdateEventDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    // ── NEW: Coordinates from frontend map ──
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [MaxLength(20)]
    public string? Status { get; set; }

    public string? Image { get; set; }
}