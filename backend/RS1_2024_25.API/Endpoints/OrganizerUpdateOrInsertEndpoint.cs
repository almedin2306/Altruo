using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.Helper.Api;
using System.Threading;
using System.Threading.Tasks;
using static RS1_2024_25.API.Endpoints.OrganizerEndpoints.OrganizerUpdateOrInsertEndpoint;

namespace RS1_2024_25.API.Endpoints.OrganizerEndpoints;

[Route("organizers")]
public class OrganizerUpdateOrInsertEndpoint(ApplicationDbContext db) : MyEndpointBaseAsync
    .WithRequest<OrganizerUpdateOrInsertRequest>
    .WithActionResult<OrganizerUpdateOrInsertResponse>
{
    [HttpPost]
    public override async Task<ActionResult<OrganizerUpdateOrInsertResponse>> HandleAsync([FromBody] OrganizerUpdateOrInsertRequest request, CancellationToken cancellationToken = default)
    {
        bool isInsert = (request.OrganizerId == null || request.OrganizerId == 0);
        Organizer? organizer;

        if (isInsert)
        {
            organizer = new Organizer();
            db.Organizers.Add(organizer);
        }
        else
        {
            organizer = await db.Organizers.FindAsync(new object[] { request.OrganizerId }, cancellationToken);

            if (organizer == null)
                throw new KeyNotFoundException("Organizer not found");
        }

        organizer.Username = request.Username;
        organizer.PasswordHash = request.PasswordHash;
        organizer.Email = request.Email;
        organizer.FirstName = request.FirstName;
        organizer.LastName = request.LastName;
        organizer.PhoneNumber = request.PhoneNumber;
        organizer.OrganizationName = request.OrganizationName;
        organizer.Status = request.Status;

        await db.SaveChangesAsync(cancellationToken);

        return new OrganizerUpdateOrInsertResponse
        {
            OrganizerId = organizer.ID,
            Username = organizer.Username,
            OrganizationName = organizer.OrganizationName,
            Status = organizer.Status
        };
    }

    public class OrganizerUpdateOrInsertRequest
    {
        public int? OrganizerId { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PhoneNumber { get; set; }
        public required string OrganizationName { get; set; }
        public required string Status { get; set; } // e.g., "approved", "pending", "rejected"
    }

    public class OrganizerUpdateOrInsertResponse
    {
        public required int OrganizerId { get; set; }
        public required string Username { get; set; }
        public required string OrganizationName { get; set; }
        public required string Status { get; set; }
    }
}
