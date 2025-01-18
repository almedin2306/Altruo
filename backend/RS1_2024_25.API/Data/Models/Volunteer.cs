namespace RS1_2024_25.API.Data.Models
{
    public class Volunteer : AppUser
    {
        
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public required string Gender { get; set; }

    }
}
