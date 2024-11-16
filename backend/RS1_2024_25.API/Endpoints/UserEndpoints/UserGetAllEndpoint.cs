using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Helper.Api;
using static RS1_2024_25.API.Endpoints.UserEndpoints.UserGetAllEndpoint;

namespace RS1_2024_25.API.Endpoints.UserEndpoints;

//bez paging i bez filtera
[Route("users")]
public class UserGetAllEndpoint(ApplicationDbContext db) : MyEndpointBaseAsync
    .WithoutRequest
    .WithResult<UserGetAllResponse[]>
{
    [HttpGet("all")]
    public override async Task<UserGetAllResponse[]> HandleAsync(CancellationToken cancellationToken = default)
    {
        var result = await db.Users
                        .Select(u => new UserGetAllResponse
                        {
                           ID = u.ID,
                           Username=u.Username,
                           PasswordHash=u.PasswordHash,
                           Email=u.Email,
                           FirstName = u.FirstName,
                           LastName = u.LastName,
                           PhoneNumber = u.PhoneNumber,
                           Role=u.Role

                        })
                        .ToArrayAsync(cancellationToken);

        return result;
    }

    public class UserGetAllResponse
    {
        public required int ID { get; set; }
        public required string Username { get; set; }
        public required string PasswordHash { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Role { get; set; }
        public bool TwoFactorEnabled { get; set; }
    }
}



   

