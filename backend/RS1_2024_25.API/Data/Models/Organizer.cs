using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.Data.Models;

public class Organizer : IMyBaseEntity
{
    [Key]
    public int ID { get; set; } // Primary Key

    [Required]
    [MaxLength(50)]
    public string Username { get; set; }

    [Required]
    [MaxLength(50)]

    public string PasswordHash { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; }

    [Required]
    [Phone]
    public string PhoneNumber { get; set; }

    [Required]
    [MaxLength(100)]
    public string OrganizationName { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } // e.g., "approved", "pending", "rejected"
}
