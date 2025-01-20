namespace RS1_2024_25.API.DTOs
{
    public class RegisterOrganizerDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public required string OrganizerName { get; set; }
        public string? Address { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
    }
}
