namespace RS1_2024_25.API.DTOs
{
    public class AvailableEventDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public int TotalVolunteersNeeded { get; set; }
        public int RegisteredCount { get; set; }
        public bool IsRegistered { get; set; }
        public EventLocationDto? EventLocation { get; set; }
    }

    public class EventLocationDto
    {
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Description { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}