using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.Helper.Api;
using System.Threading;
using System.Threading.Tasks;
using static RS1_2024_25.API.Endpoints.OrganizerEndpoints.OrganizerGetByIdEndpoint;

namespace RS1_2024_25.API.Endpoints.OrganizerEndpoints;

[Route("organizers")]
public class OrganizerGetByIdEndpoint(ApplicationDbContext db) : MyEndpointBaseAsync
    .WithRequest<int>
    .WithActionResult
{
    [HttpGet("{id}")]
    public override async Task<ActionResult> HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var organizer = await db.AppUsers.FindAsync(new object[] { id }, cancellationToken);

        if (organizer == null)
            return NotFound("Organizer not found");

        //return new OrganizerGetByIdResponse
        //{
        //    OrganizerId = organizer.ID,
        //    Username = organizer.Username,
        //    PasswordHash = organizer.PasswordHash,
        //    OrganizationName = organizer.OrganizationName,
        //    Status = organizer.Status,
        //    FirstName = organizer.FirstName,
        //    LastName = organizer.LastName,
        //    Email = organizer.Email,
        //    PhoneNumber = organizer.PhoneNumber
        //};
        return Unauthorized("Dsadas");
    }

    public class OrganizerGetByIdResponse
    {
        public required int OrganizerId { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }

        public required string OrganizationName { get; set; }
        public required string Status { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
