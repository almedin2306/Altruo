namespace RS1_2024_25.API.DTOs.Events;

public class EventVolunteerDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsPresent { get; set; }
    public int TotalHours { get; set; }
    public int TotalParticipations { get; set; }
    public List<string> Interests { get; set; } = new();
    public string? AssignedTaskName { get; set; }
    public int? AssignmentId { get; set; }
}

public class ToggleAttendanceDto
{
    public bool IsPresent { get; set; }
}

public class AssignVolunteerDto
{
    public int VolunteerId { get; set; }
    public int TaskId { get; set; }
}