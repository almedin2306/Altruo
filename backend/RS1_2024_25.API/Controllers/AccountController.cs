using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Interfaces;
using System.Security.Claims;       
using System.Security.Cryptography;
using System.Text;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(ApplicationDbContext dbContext, ITokenService tokenService) : ControllerBase
    {

        // ===================== REGISTER VOLUNTEER =====================
        [AllowAnonymous]
        [HttpPost("register/volunteer")]
        public async Task<ActionResult<RegisterResponseDto>> RegisterVolunteer(
            RegisterVolunteerDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(dto.Email) ||
               string.IsNullOrEmpty(dto.Password) ||
               string.IsNullOrEmpty(dto.PhoneNumber) ||
               string.IsNullOrEmpty(dto.FirstName) ||
               string.IsNullOrEmpty(dto.LastName))
            {
                return BadRequest("Some of required fields are not filled");
            }

            if (await EmailExists(dto.Email, cancellationToken))
                return BadRequest("The account with the entered email already exists");

            using var hmac = new HMACSHA512();

            byte[]? profilePictureBytes = null;
            if (!string.IsNullOrEmpty(dto.ProfilePicture))
            {
                try
                {
                    profilePictureBytes = Convert.FromBase64String(dto.ProfilePicture);
                }
                catch (FormatException)
                {
                    return BadRequest("Invalid base64 image data");
                }
            }

            var volunteerRole = await dbContext.Roles.FindAsync(3);
            if (volunteerRole == null) return StatusCode(500, "Role 'Volunteer' not found. Run migrations and seed.");

            var newVolunteer = new Volunteer
            {
                Email = dto.Email,
                PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))),
                PasswordSalt = Convert.ToBase64String(hmac.Key),
                PhoneNumber = dto.PhoneNumber,
                RoleId = 3,
                Role = volunteerRole,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfRegistration = DateTime.UtcNow,
                City = dto.City,
                Country = dto.Country,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                ProfilePicture = profilePictureBytes,   
            };

            dbContext.AppUsers.Add(newVolunteer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new RegisterResponseDto
            {
                Email = newVolunteer.Email,
                Id = newVolunteer.Id,
                Token = tokenService.CreateToken(newVolunteer)
            };
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserMeResponseDto>> GetMe(CancellationToken cancellationToken = default)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Invalid token claims");

            var user = await dbContext.AppUsers
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
                return NotFound("User not found");

            string? profilePictureBase64 = null;
            if (user.ProfilePicture != null && user.ProfilePicture.Length > 0)
                profilePictureBase64 = Convert.ToBase64String(user.ProfilePicture);

            return Ok(new UserMeResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Role = user.Role?.Name ?? string.Empty,
                ProfilePicture = profilePictureBase64
            });
        }


        // ===================== REGISTER ORGANIZER =====================
        [AllowAnonymous]
        [HttpPost("register/organizer")]
        public async Task<ActionResult<RegisterResponseDto>> RegisterOrganizer(
            [FromBody] RegisterOrganizerDto dto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(dto.Email) ||
                string.IsNullOrEmpty(dto.Password) ||
                string.IsNullOrEmpty(dto.PhoneNumber) ||
                string.IsNullOrEmpty(dto.OrganizerName) ||
                string.IsNullOrEmpty(dto.City) ||
                string.IsNullOrEmpty(dto.Country))
            {
                return BadRequest("Some required fields are not filled.");
            }

            if (await EmailExists(dto.Email, cancellationToken))
                return BadRequest("The account with the entered email already exists.");

            using var hmac = new HMACSHA512();

            byte[]? profilePictureBytes = null;
            if (!string.IsNullOrEmpty(dto.ProfilePicture))
            {
                try
                {
                    profilePictureBytes = Convert.FromBase64String(dto.ProfilePicture);
                }
                catch (FormatException)
                {
                    return BadRequest("Invalid base64 image data");
                }
            }

            var organizerRole = await dbContext.Roles.FindAsync(2);
            if (organizerRole == null) return StatusCode(500, "Role 'Organizer' not found. Run migrations and seed.");

            var newOrganizer = new Organizer
            {
                Email = dto.Email,
                PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))),
                PasswordSalt = Convert.ToBase64String(hmac.Key),
                PhoneNumber = dto.PhoneNumber,
                RoleId = 2,
                Role = organizerRole,
                OrganizerName = dto.OrganizerName,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country,
                ProfilePicture = profilePictureBytes,
                DateOfRegistration = DateTime.UtcNow,
                Status = "pending"
            };

            dbContext.AppUsers.Add(newOrganizer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new RegisterResponseDto
            {
                Email = newOrganizer.Email,
                Id = newOrganizer.Id,
                Token = tokenService.CreateToken(newOrganizer)
            };
        }


        // ===================== LOGIN =====================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(
            LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
                return BadRequest("You need to enter both email and password");

            var user = await dbContext.AppUsers
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email == loginDto.Email, cancellationToken);

            if (user == null)
                return Unauthorized("The user with the entered data does not exist");

            byte[] storedPasswordHash = Convert.FromBase64String(user.PasswordHash);
            byte[] storedPasswordSalt = Convert.FromBase64String(user.PasswordSalt);

            using var hmac = new HMACSHA512(storedPasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

            if (!computedHash.SequenceEqual(storedPasswordHash))
                return Unauthorized("Invalid password");

            return Ok(new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = tokenService.CreateToken(user),
                Role = user.Role?.Name ?? string.Empty
            });
        }


        // ===================== HELPER =====================
        private async Task<bool> EmailExists(string email, CancellationToken cancellationToken)
        {
            return await dbContext.AppUsers
                .AnyAsync(x => x.Email == email, cancellationToken);
        }
    }
}