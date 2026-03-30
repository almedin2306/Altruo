namespace RS1_2024_25.API.DTOs.Events;

public class EventDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Location { get; set; } = string.Empty;
    public double? Latitude { get; set; }      // ── NEW ──
    public double? Longitude { get; set; }     // ── NEW ──
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public int OrganizerId { get; set; }
    public string? Image { get; set; }

    // Stats
    public int TotalVolunteers { get; set; }
    public int PresentVolunteers { get; set; }
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int CompletedTasks { get; set; }

    public List<TaskDto> Tasks { get; set; } = new();
    public List<EventVolunteerDto> Volunteers { get; set; } = new();
}