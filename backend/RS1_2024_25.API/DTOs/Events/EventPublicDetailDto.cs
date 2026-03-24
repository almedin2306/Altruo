namespace RS1_2024_25.API.DTOs.Events;

public class EventPublicDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public int OrganizerId { get; set; }
    public string? Image { get; set; }

    // Only aggregate stats
    public int TotalVolunteers { get; set; }
    public int TotalTasks { get; set; }

    // Tasks with names/descriptions but NO volunteer details inside them
    public List<PublicTaskDto> Tasks { get; set; } = new();
}

public class PublicTaskDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RequiredVolunteers { get; set; }
    public int AssignedVolunteersCount { get; set; }
    public string Status { get; set; } = string.Empty;
}