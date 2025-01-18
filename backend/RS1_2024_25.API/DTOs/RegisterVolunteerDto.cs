namespace RS1_2024_25.API.DTOs
{
    public class RegisterVolunteerDto
    {
        public required string Email { get; set; }
        public required string Password{ get; set; }
        public required string PhoneNumber { get; set; }
        public required int RoleId { get; set; }
        public string? ProfilePicture { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public required string Gender { get; set;}

    }
}
