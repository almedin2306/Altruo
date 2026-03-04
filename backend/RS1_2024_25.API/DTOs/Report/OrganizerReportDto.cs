namespace RS1_2024_25.API.DTOs.Report
{
    public class OrganizerSummaryDto
    {
        public int TotalEvents { get; set; }
        public int TotalVolunteers { get; set; }
        public int TotalHours { get; set; }
    }

    public class EventReportDetailDto
    {
        public string Title { get; set; } = "";
        public string Location { get; set; } = "";
        public string Type { get; set; } = "";
        public string Description { get; set; } = "";
        public int Volunteers { get; set; }
        public int Hours { get; set; }
        public int Tasks { get; set; }
        public string Status { get; set; } = "";
        public DateTime StartDate { get; set; }
    }

    public class OrganizerMonthlyActivityDto
    {
        public List<string> Labels { get; set; } = new();
        public List<int> EventCounts { get; set; } = new();
        public List<int> VolunteerCounts { get; set; } = new();
    }

    public class OrganizerReportDto
    {
        public OrganizerSummaryDto Summary { get; set; } = new();
        public List<EventReportDetailDto> Events { get; set; } = new();
        public OrganizerMonthlyActivityDto MonthlyActivity { get; set; } = new();
    }
}