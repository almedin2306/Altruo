using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(ApplicationDbContext dbContext, ITokenService tokenService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register/volunteer")]

        public async Task<ActionResult<RegisterResponseDto>> Register(RegisterVolunteerDto registerVolunteerDto, CancellationToken cancellationToken = default)
        {
            //validation

            if(string.IsNullOrEmpty(registerVolunteerDto.Email) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.Password) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.PhoneNumber) == true ||
               registerVolunteerDto.RoleId == 0 ||
               string.IsNullOrEmpty(registerVolunteerDto.FirstName) == true ||
               string.IsNullOrEmpty(registerVolunteerDto.LastName) == true) 
            {
                return BadRequest("Some of required fields are not filled");
            }

            if (await EmailExists(registerVolunteerDto.Email))
                return BadRequest("The account with the entered email already exists");
            
            
            using var hmac = new HMACSHA512();

            var passwordHash=hmac.ComputeHash(Encoding.UTF8.GetBytes(registerVolunteerDto.Password));
            var passwordSalt = hmac.Key;

            Role role=await dbContext.Roles.FirstOrDefaultAsync(r=>r.Id==registerVolunteerDto.RoleId,cancellationToken);

            var newVolunteer = new Volunteer
            {
                Email = registerVolunteerDto.Email,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt=Convert.ToBase64String(passwordSalt),
                PhoneNumber = registerVolunteerDto.PhoneNumber,
                RoleId=registerVolunteerDto.RoleId,
                Role=role,
                FirstName=registerVolunteerDto.FirstName,
                LastName=registerVolunteerDto.LastName,
                DateOfRegistration = DateTime.UtcNow,
                City=registerVolunteerDto.City,
                Country=registerVolunteerDto.Country,
                DateOfBirth=registerVolunteerDto.DateOfBirth,
                Gender=registerVolunteerDto.Gender
                
                
            };
            
            dbContext.AppUsers.Add(newVolunteer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return  new RegisterResponseDto { Email=newVolunteer.Email, Id=newVolunteer.Id, Token=tokenService.CreateToken(newVolunteer)};
        }

        private async Task<bool> EmailExists(string email, CancellationToken cancellationToken=default)
        {
            return await dbContext.AppUsers.AnyAsync(u=>u.Email == email, cancellationToken);
        }

        [AllowAnonymous]
        [HttpPost("login")]

        public async Task<ActionResult<LoginResponseDto>> Login (LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            //validation

            if (string.IsNullOrEmpty(loginDto.Email)==true   || string.IsNullOrEmpty(loginDto.Password) == true)
                return BadRequest("You need to enter both, email and password");


            var user=await dbContext.AppUsers.Include(u=>u.Role).FirstOrDefaultAsync(x=>
            x.Email== loginDto.Email,cancellationToken);

            if (user==null)
            {
                return Unauthorized("The user with the entered data does not exist");
            }

            byte[] storedPasswordHash = Convert.FromBase64String(user.PasswordHash);
            byte[] storedPasswordSalt = Convert.FromBase64String(user.PasswordSalt);

            using var hmac = new HMACSHA512(storedPasswordSalt);

            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

            for(int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != storedPasswordHash[i])
                    return Unauthorized("Invalid password");
            }

            return new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = tokenService.CreateToken(user)

            };

        }

        [AllowAnonymous]
        [HttpPost("register/organizer")]
        public async Task<ActionResult<RegisterResponseDto>> RegisterOrganizer(
    [FromBody] RegisterOrganizerDto registerOrganizerDto,
    CancellationToken cancellationToken = default)
        {
            // 1) Validate required fields
            if (string.IsNullOrEmpty(registerOrganizerDto.Email) ||
                string.IsNullOrEmpty(registerOrganizerDto.Password) ||
                string.IsNullOrEmpty(registerOrganizerDto.PhoneNumber) ||
                string.IsNullOrEmpty(registerOrganizerDto.OrganizerName) ||
                string.IsNullOrEmpty(registerOrganizerDto.City) ||
                string.IsNullOrEmpty(registerOrganizerDto.Country))
            {
                return BadRequest("Some required fields are not filled.");
            }

            // 2) Check if email exists
            if (await EmailExists(registerOrganizerDto.Email, cancellationToken))
                return BadRequest("The account with the entered email already exists.");

            // 3) Hash the password
            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerOrganizerDto.Password));
            var passwordSalt = hmac.Key;

            // 4) Convert raw base64 string (if present) into a byte array
            byte[]? profilePictureBytes = null;
            if (!string.IsNullOrEmpty(registerOrganizerDto.ProfilePicture))
            {
                try
                {
                    // The string is "iVBORw0KGgoAAA..." with no prefix
                    profilePictureBytes = Convert.FromBase64String(registerOrganizerDto.ProfilePicture);
                }
                catch (FormatException ex)
                {
                    // If it fails, your raw base64 is invalid or truncated
                    return BadRequest("Invalid base64 image data");
                }
            }
            Role role = await dbContext.Roles.FirstOrDefaultAsync(r => r.Id == 1, cancellationToken);
            // 5) Create the new Organizer
            var newOrganizer = new Organizer
            {
                Email = registerOrganizerDto.Email,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
                PhoneNumber = registerOrganizerDto.PhoneNumber,
                RoleId = 1,
                Role=role,
                OrganizerName = registerOrganizerDto.OrganizerName,
                Address = registerOrganizerDto.Address,
                City = registerOrganizerDto.City,
                Country = registerOrganizerDto.Country,
                ProfilePicture = profilePictureBytes, // store as byte[]
                DateOfRegistration = DateTime.UtcNow,
                Status = "pending"
            };

            dbContext.AppUsers.Add(newOrganizer);
            await dbContext.SaveChangesAsync(cancellationToken);

            // 6) Return response
            return new RegisterResponseDto
            {
                Email = newOrganizer.Email,
                Id = newOrganizer.Id,
                Token = tokenService.CreateToken(newOrganizer)
            };
        }




        [HttpGet("organizer/image/{id}")]
        public async Task<IActionResult> GetOrganizerImageBase64(int id)
        {
            var organizer = await dbContext.AppUsers.OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organizer == null)
                return NotFound("Organizer not found.");

            if (organizer.ProfilePicture == null || organizer.ProfilePicture.Length == 0)
                return NotFound("No profile picture.");

            // Convert the byte[] to a base64 string
            // optionally prepend: "data:image/png;base64,"
            var base64 = Convert.ToBase64String(organizer.ProfilePicture);

            // Return as JSON
            return Ok(new { base64Image = $"data:image/png;base64,{base64}" });
        }


    }
}
