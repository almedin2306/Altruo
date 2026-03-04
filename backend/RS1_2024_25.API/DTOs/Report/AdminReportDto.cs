namespace RS1_2024_25.API.DTOs.Report
{
    public class AdminPlatformSummaryDto
    {
        public int TotalOrganizations { get; set; }
        public int TotalVolunteers { get; set; }
        public int TotalEvents { get; set; }
        public int TotalHoursLogged { get; set; }
        public int ActiveEvents { get; set; }
        public int CompletedEvents { get; set; }
        public int PendingOrganizations { get; set; }
    }

    public class TopOrganizerDto
    {
        public int OrganizerId { get; set; }
        public string OrganizerName { get; set; } = "";
        public string Email { get; set; } = "";
        public int EventCount { get; set; }
        public int TotalVolunteers { get; set; }
    }

    public class TopVolunteerDto
    {
        public int VolunteerId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int EventsParticipated { get; set; }
        public int TotalHours { get; set; }
    }

    public class CategoryDistributionDto
    {
        public string CategoryName { get; set; } = "";
        public int EventCount { get; set; }
    }

    public class EventStatusDistributionDto
    {
        public string Status { get; set; } = "";
        public int Count { get; set; }
    }

    public class PlatformMonthlyActivityDto
    {
        public List<string> Labels { get; set; } = new();
        public List<int> NewOrganizations { get; set; } = new();
        public List<int> NewVolunteers { get; set; } = new();
        public List<int> NewEvents { get; set; } = new();
    }

    public class RecentEventDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string OrganizerName { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime StartDate { get; set; }
        public string Location { get; set; } = "";
    }

    public class AdminReportDto
    {
        public AdminPlatformSummaryDto Summary { get; set; } = new();
        public List<TopOrganizerDto> TopOrganizers { get; set; } = new();
        public List<TopVolunteerDto> TopVolunteers { get; set; } = new();
        public List<CategoryDistributionDto> CategoryDistribution { get; set; } = new();
        public List<EventStatusDistributionDto> EventStatusDistribution { get; set; } = new();
        public PlatformMonthlyActivityDto MonthlyActivity { get; set; } = new();
        public List<RecentEventDto> RecentEvents { get; set; } = new();
    }
}