using System.ComponentModel.DataAnnotations.Schema;

namespace RS1_2024_25.API.Data.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required string PasswordSalt { get; set; }
        public required string PhoneNumber { get; set; }
        public string? ProfilePicture { get; set; }
        public required DateTime DateOfRegistration { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }

        public required int RoleId { get; set; }

        [ForeignKey(nameof(RoleId))]
        public Role? Role { get; set; }

    }
}
