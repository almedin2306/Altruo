namespace RS1_2024_25.API.DTOs.Events;

public class TaskDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RequiredVolunteers { get; set; }
    public int AssignedVolunteersCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public List<TaskVolunteerDto> AssignedVolunteers { get; set; } = new();
}

public class TaskVolunteerDto
{
    public int AssignmentId { get; set; }
    public int VolunteerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime AssignedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}