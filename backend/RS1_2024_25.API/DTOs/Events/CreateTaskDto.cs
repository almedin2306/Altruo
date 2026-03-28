using System.ComponentModel.DataAnnotations;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.DTOs.Events;

public class CreateTaskDto
{
    [Required(ErrorMessage = "Task name is required.")]
    [MinLength(2, ErrorMessage = "Task name must be at least 2 characters.")]
    [MaxLength(100, ErrorMessage = "Task name must not exceed 100 characters.")]
    [NoHtml]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    [NoHtml]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Required volunteers count is required.")]
    [Range(1, 1000, ErrorMessage = "Required volunteers must be between 1 and 1000.")]
    public int RequiredVolunteers { get; set; }
}

public class UpdateTaskDto
{
    [Required(ErrorMessage = "Task name is required.")]
    [MinLength(2, ErrorMessage = "Task name must be at least 2 characters.")]
    [MaxLength(100, ErrorMessage = "Task name must not exceed 100 characters.")]
    [NoHtml]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    [NoHtml]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Required volunteers count is required.")]
    [Range(1, 1000, ErrorMessage = "Required volunteers must be between 1 and 1000.")]
    public int RequiredVolunteers { get; set; }
}