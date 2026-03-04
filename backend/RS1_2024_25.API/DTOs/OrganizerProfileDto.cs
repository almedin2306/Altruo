namespace RS1_2024_25.API.DTOs
{
    public class OrganizerProfileDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string OrganizerName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? ProfilePictureBase64 { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime DateOfRegistration { get; set; }
    }
}