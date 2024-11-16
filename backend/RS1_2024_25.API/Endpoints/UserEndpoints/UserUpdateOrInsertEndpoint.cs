using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.Helper.Api;
using RS1_2024_25.API.Services;
using static RS1_2024_25.API.Endpoints.UserEndpoints.UserUpdateOrInsertEndpoint;

namespace RS1_2024_25.API.Endpoints.UserEndpoints
{
    [Route("users")]
    public class UserUpdateOrInsertEndpoint(ApplicationDbContext db, MyAuthService myAuthService) : MyEndpointBaseAsync
        .WithRequest<UserUpdateOrInsertRequest>
        .WithActionResult<UserUpdateOrInsertResponse>
    {
        [HttpPost]  // Using POST to support both create and update
        public override async Task<ActionResult<UserUpdateOrInsertResponse>> HandleAsync([FromBody] UserUpdateOrInsertRequest request, CancellationToken cancellationToken = default)
        {

            //MyAuthInfo myAuthInfo = myAuthService.GetAuthInfo();
            //if (!myAuthInfo.IsLoggedIn)
            //{
            //    return Unauthorized();
            //}

            // Check if we're performing an insert or update based on the ID value
            bool isInsert = (request.ID == null || request.ID == 0);
            User? user;

            if (isInsert)
            {
                // Insert operation: create a new city entity
                user = new User();
                db.Users.Add(user); // Add the new city to the context
            }
            else
            {
                // Update operation: retrieve the existing city
                user = await db.Users.FindAsync(new object[] { request.ID }, cancellationToken);

                if (user == null)
                {
                    throw new KeyNotFoundException("User not found");
                }
            }

            // Set common properties for both insert and update operations
            user.ID = request.ID;
            user.Username = request.Username;
            user.PasswordHash = request.PasswordHash;
            user.Email = request.Email;
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.Role = request.Role;

            // Save changes to the database
            await db.SaveChangesAsync(cancellationToken);

            return new UserUpdateOrInsertResponse
            {
                ID = user.ID,
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                PasswordHash=user.PasswordHash,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role

        };
        }

        public class UserUpdateOrInsertRequest
        {
            public required int ID { get; set; }
            public required string Username { get; set; }
            public required string PasswordHash { get; set; }
            public required string Email { get; set; }
            public required string FirstName { get; set; }
            public required string LastName { get; set; }
            public required string PhoneNumber { get; set; }
            public required string Role { get; set; }
           
        }

        public class UserUpdateOrInsertResponse
        {
            public required int ID { get; set; }
            public required string Username { get; set; }
            public required string PasswordHash { get; set; }
            public required string Email { get; set; }
            public required string FirstName { get; set; }
            public required string LastName { get; set; }
            public required string PhoneNumber { get; set; }
            public required string Role { get; set; }
            
        }
    }
}







