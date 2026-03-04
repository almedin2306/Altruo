namespace RS1_2024_25.API.DTOs
{
    public class OrganizerProfileUpdateDto
    {
        public string OrganizerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; } // base64 string, null = don't change
    }
}