using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Helper.Api;
using System.Threading;
using System.Threading.Tasks;

namespace RS1_2024_25.API.Endpoints.OrganizerEndpoints;

[Route("organizers")]
public class OrganizerDeleteEndpoint(ApplicationDbContext db) : MyEndpointBaseAsync
    .WithRequest<int>
    .WithoutResult
{
    [HttpDelete("{id}")]
    public override async Task HandleAsync(int id, CancellationToken cancellationToken = default)
    {
        var organizer = await db.Organizers.SingleOrDefaultAsync(x => x.ID == id, cancellationToken);

        if (organizer == null)
            throw new KeyNotFoundException("Organizer not found");

        db.Organizers.Remove(organizer);
        await db.SaveChangesAsync(cancellationToken);
    }
}
