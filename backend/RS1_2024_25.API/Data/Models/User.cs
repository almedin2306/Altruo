using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;
namespace RS1_2024_25.API.Data.Models
{
    public class User:IMyBaseEntity
    {
        [Key]
        public int ID { get; set; } // Primary Key
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; } 
        public bool TwoFactorEnabled { get; set; }
        //public string? Interests { get; set; }
    }
}
