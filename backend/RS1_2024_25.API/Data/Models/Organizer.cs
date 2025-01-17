using RS1_2024_25.API.Helper;
using System.ComponentModel.DataAnnotations;

namespace RS1_2024_25.API.Data.Models;

public class Organizer : AppUser
{
    public required string OrganizerName { get; set; }
    public string? Address { get; set; }

    public required string Status { get; set; } // e.g., "approved", "pending", "rejected"
}
