using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.DTOs.Events;

public class CreateTaskDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public int RequiredVolunteers { get; set; }
}

public class UpdateTaskDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public int RequiredVolunteers { get; set; }
}