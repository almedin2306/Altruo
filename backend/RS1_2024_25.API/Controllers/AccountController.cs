using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        // ===================== REGISTER VOLUNTEER =====================
        [AllowAnonymous]
        [HttpPost("register/volunteer")]
        public async Task<ActionResult<RegisterResponseDto>> RegisterVolunteer(
            RegisterVolunteerDto dto, CancellationToken cancellationToken = default)
        {
            // Validacija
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

            // Server UVIJEK dodjeljuje RoleId=3 (Volunteer) — klijent ne bira
            var volunteerRole = await dbContext.Roles.FindAsync(3);
            if (volunteerRole == null) return StatusCode(500, "Role 'Volunteer' not found. Run migrations and seed.");

            var newVolunteer = new Volunteer
            {
                Email = dto.Email,
                PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))),
                PasswordSalt = Convert.ToBase64String(hmac.Key),
                PhoneNumber = dto.PhoneNumber,
                RoleId = 3, // HARDCODED — Volunteer
                Role = volunteerRole,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfRegistration = DateTime.UtcNow,
                City = dto.City,
                Country = dto.Country,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender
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


        // ===================== REGISTER ORGANIZER =====================
        [AllowAnonymous]
        [HttpPost("register/organizer")]
        public async Task<ActionResult<RegisterResponseDto>> RegisterOrganizer(
            [FromBody] RegisterOrganizerDto dto, CancellationToken cancellationToken = default)
        {
            // Validacija
            if (string.IsNullOrEmpty(dto.Email) ||
                string.IsNullOrEmpty(dto.Password) ||
                string.IsNullOrEmpty(dto.PhoneNumber) ||
                string.IsNullOrEmpty(dto.OrganizerName) ||
                string.IsNullOrEmpty(dto.City) ||
                string.IsNullOrEmpty(dto.Country))
            {
                return BadRequest("Some required fields are not filled.");
            }

            // Email format
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest("Invalid email format.");
            }

            // Password strength
            if (dto.Password.Length < 8 ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[A-Z]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[a-z]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"\d") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[!@#$%^&*(),.?"":{}|<>]"))
            {
                return BadRequest("Password must be at least 8 characters and contain uppercase, lowercase, number, and special character.");
            }

            // Organizer name min length
            if (dto.OrganizerName.Trim().Length < 2)
            {
                return BadRequest("Organizer name must be at least 2 characters.");
            }

            // Phone number format: optional +, then digits and spaces, 9-16 chars total
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.PhoneNumber.Trim(),
                @"^\+?\d[\d\s]{7,14}\d$"))
            {
                return BadRequest("Invalid phone number format.");
            }

            // City min length
            if (dto.City.Trim().Length < 2)
            {
                return BadRequest("City must be at least 2 characters.");
            }

            // Address (optional, but if provided must be >= 2 chars)
            if (!string.IsNullOrEmpty(dto.Address) && dto.Address.Trim().Length < 2)
            {
                return BadRequest("Address must be at least 2 characters if provided.");
            }

            if (await EmailExists(dto.Email, cancellationToken))
                return BadRequest("The account with the entered email already exists.");

            using var hmac = new HMACSHA512();

            // Slika (opciono)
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

            // Server UVIJEK dodjeljuje RoleId=2 (Organizer)
            var organizerRole = await dbContext.Roles.FindAsync(2);
            if (organizerRole == null) return StatusCode(500, "Role 'Organizer' not found. Run migrations and seed.");

            var newOrganizer = new Organizer
            {
                Email = dto.Email,
                PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password))),
                PasswordSalt = Convert.ToBase64String(hmac.Key),
                PhoneNumber = dto.PhoneNumber,
                RoleId = 2, // HARDCODED — Organizer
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


        // ===================== LOGIN (svi korisnici) =====================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(
            LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
                return BadRequest("You need to enter both email and password");

            // OBAVEZNO .Include(u => u.Role) — inače TokenService pada jer je Role null!
            var user = await dbContext.AppUsers
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email == loginDto.Email, cancellationToken);

            if (user == null)
                return Unauthorized("The user with the entered data does not exist");

            // Verificiraj password
            byte[] storedPasswordHash = Convert.FromBase64String(user.PasswordHash);
            byte[] storedPasswordSalt = Convert.FromBase64String(user.PasswordSalt);

            using var hmac = new HMACSHA512(storedPasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password));

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != storedPasswordHash[i])
                    return Unauthorized("Invalid password");
            }

            return new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = tokenService.CreateToken(user),
                Role = user.Role!.Name
            };
        }


        // ===================== GET CURRENT USER INFO =====================
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<LoginResponseDto>> GetCurrentUser(CancellationToken cancellationToken)
        {
            // Dohvati userId iz JWT claimova
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var user = await dbContext.AppUsers
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null) return NotFound();

            return new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = "", // Ne generišemo novi token ovdje
                Role = user.Role!.Name
            };
        }


        // ===================== GET ORGANIZER IMAGE =====================
        [HttpGet("organizer/image/{id}")]
        public async Task<IActionResult> GetOrganizerImageBase64(int id)
        {
            var organizer = await dbContext.AppUsers.OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organizer == null)
                return NotFound("Organizer not found.");

            if (organizer.ProfilePicture == null || organizer.ProfilePicture.Length == 0)
                return NotFound("No profile picture.");

            var base64 = Convert.ToBase64String(organizer.ProfilePicture);
            return Ok(new { base64Image = $"data:image/png;base64,{base64}" });
        }


        // ===================== GET ORGANIZER PROFILE =====================
        [Authorize(Roles = "Organizer")]
        [HttpGet("organizer/profile")]
        public async Task<ActionResult<OrganizerProfileDto>> GetOrganizerProfile(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var organizer = await dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == userId, cancellationToken);

            if (organizer == null) return NotFound("Organizer not found.");

            string? profilePicBase64 = null;
            if (organizer.ProfilePicture != null && organizer.ProfilePicture.Length > 0)
            {
                profilePicBase64 = $"data:image/png;base64,{Convert.ToBase64String(organizer.ProfilePicture)}";
            }

            return Ok(new OrganizerProfileDto
            {
                Id = organizer.Id,
                Email = organizer.Email,
                PhoneNumber = organizer.PhoneNumber,
                OrganizerName = organizer.OrganizerName,
                Address = organizer.Address,
                City = organizer.City,
                Country = organizer.Country,
                ProfilePictureBase64 = profilePicBase64,
                Status = organizer.Status,
                DateOfRegistration = organizer.DateOfRegistration
            });
        }


        // ===================== UPDATE ORGANIZER PROFILE =====================
        [Authorize(Roles = "Organizer")]
        [HttpPut("organizer/profile")]
        public async Task<IActionResult> UpdateOrganizerProfile(
            [FromBody] OrganizerProfileUpdateDto dto, CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var organizer = await dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == userId, cancellationToken);

            if (organizer == null) return NotFound("Organizer not found.");

            // Validate required fields
            if (string.IsNullOrEmpty(dto.OrganizerName) ||
                string.IsNullOrEmpty(dto.PhoneNumber) ||
                string.IsNullOrEmpty(dto.City) ||
                string.IsNullOrEmpty(dto.Country))
            {
                return BadRequest("Organization name, phone number, city, and country are required.");
            }

            organizer.OrganizerName = dto.OrganizerName;
            organizer.PhoneNumber = dto.PhoneNumber;
            organizer.Address = dto.Address;
            organizer.City = dto.City;
            organizer.Country = dto.Country;

            // Update profile picture only if a new one is provided
            if (!string.IsNullOrEmpty(dto.ProfilePicture))
            {
                try
                {
                    organizer.ProfilePicture = Convert.FromBase64String(dto.ProfilePicture);
                }
                catch (FormatException)
                {
                    return BadRequest("Invalid base64 image data.");
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            return Ok(new { message = "Profile updated successfully." });
        }


        // ===================== DELETE ORGANIZER ACCOUNT =====================
        [Authorize(Roles = "Organizer")]
        [HttpDelete("organizer/profile")]
        public async Task<IActionResult> DeleteOrganizerAccount(CancellationToken cancellationToken)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim.Value);
            var organizer = await dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == userId, cancellationToken);

            if (organizer == null) return NotFound("Organizer not found.");

            var events = dbContext.Events.Where(e => e.OrganizerId == userId);
            dbContext.Events.RemoveRange(events);

            dbContext.AppUsers.Remove(organizer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { message = "Account deleted successfully." });
        }


        // ===================== HELPER =====================
        private async Task<bool> EmailExists(string email, CancellationToken cancellationToken = default)
        {
            return await dbContext.AppUsers.AnyAsync(u => u.Email == email, cancellationToken);
        }

    }
}
