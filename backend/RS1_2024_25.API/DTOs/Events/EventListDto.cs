namespace RS1_2024_25.API.DTOs.Events;

public class EventListDto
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
    public int VolunteerCount { get; set; }
    public int TaskCount { get; set; }
    public string? Image { get; set; }
}