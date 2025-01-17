using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Helper.Api;
using System.Threading;
using System.Threading.Tasks;
using static RS1_2024_25.API.Endpoints.OrganizerEndpoints.OrganizerGetAllEndpoint;

namespace RS1_2024_25.API.Endpoints.OrganizerEndpoints;

[Route("organizers")]
public class OrganizerGetAllEndpoint(ApplicationDbContext db) : MyEndpointBaseAsync
    .WithoutRequest
    .WithResult<OrganizerGetAllResponse[]>
{
    [HttpGet("all")]
    public override async Task<OrganizerGetAllResponse[]> HandleAsync(CancellationToken cancellationToken = default)
    {
        var result = await db.AppUsers
                        .Select(o => new OrganizerGetAllResponse
                        {
                            OrganizerId = 2,
                            Username = "test",
                            OrganizationName = "test",
                            Status="test"
                           
                        })
                        .ToArrayAsync(cancellationToken);

        return result;
    }

    public class OrganizerGetAllResponse
    {
        public required int OrganizerId { get; set; }
        public required string Username { get; set; }
        public required string OrganizationName { get; set; }
        public required string Status { get; set; } // e.g., "approved", "pending", "rejected"
    }
}
