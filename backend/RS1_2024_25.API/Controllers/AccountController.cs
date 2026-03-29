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
using RS1_2024_25.API.Helper;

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
                return BadRequest("Some of required fields are not filled.");
            }

            // Email format
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return BadRequest("Invalid email format.");
            }

            // Password strength — isti kriteriji kao za organizatora
            if (dto.Password.Length < 8 ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[A-Z]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[a-z]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"\d") ||
                !System.Text.RegularExpressions.Regex.IsMatch(dto.Password, @"[!@#$%^&*(),.?"":{}|<>]"))
            {
                return BadRequest("Password must be at least 8 characters and contain uppercase, lowercase, number, and special character.");
            }

            // Ime i prezime — minimalna dužina
            if (dto.FirstName.Trim().Length < 2)
                return BadRequest("First name must be at least 2 characters.");

            if (dto.LastName.Trim().Length < 2)
                return BadRequest("Last name must be at least 2 characters.");

            // Broj telefona — isti format kao za organizatora
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.PhoneNumber.Trim(),
                @"^\+?\d[\d\s]{7,14}\d$"))
            {
                return BadRequest("Invalid phone number format.");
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
                Token = string.Empty  // No token until verified org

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


            if (user is Organizer organizer)
            {
                if (organizer.Status == "pending")
                    return Unauthorized("Your account is awaiting admin approval. Please try again later.");

                if (organizer.Status == "rejected")
                    return StatusCode(403, "Your account has been rejected. Please contact support for more information.");

                // Samo "approved" organizatori prolaze dalje
                if (organizer.Status != "approved")
                    return StatusCode(403, "Your account status does not allow login. Your account may still be pending admin approval.");
            }

            // Kreiranje access + refresh tokena
            var accessToken = tokenService.CreateToken(user);
            var refreshToken = tokenService.CreateRefreshToken();

            // Stari tokeni se samo revokuju (soft delete) — čuva se audit trail
            var existingTokens = await dbContext.RefreshTokens
                .Where(rt => rt.UserId == user.Id && !rt.IsRevoked)
                .ToListAsync(cancellationToken);
            foreach (var old in existingTokens) old.IsRevoked = true;

            dbContext.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });
            await dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = accessToken,
                Role = user.Role?.Name ?? string.Empty,
                RefreshToken = refreshToken,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15)
            });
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

            // Full recursive cleanup of all child records + organizer itself
            await Helper.OrganizerCleanupHelper.CleanupAndRemoveOrganizer(dbContext, userId, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { message = "Account deleted successfully." });
        }



        // ===================== REFRESH TOKEN =====================
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<ActionResult<LoginResponseDto>> Refresh(
            [FromBody] RefreshRequestDto dto, CancellationToken cancellationToken = default)
        {
            // Pronađi aktivni refresh token u bazi
            var stored = await dbContext.RefreshTokens
                .Include(rt => rt.User)
                    .ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken, cancellationToken);

            if (stored == null || !stored.IsActive)
                return Unauthorized("Refresh token nije validan ili je istekao. Molimo prijavite se ponovo.");

            var user = stored.User!;


            if (user is Organizer organizer && organizer.Status != "approved")
            {
                stored.IsRevoked = true;
                await dbContext.SaveChangesAsync(cancellationToken);
                return Unauthorized("Your organizer account is no longer approved. Please contact support.");
            }




            // Rotacija — stari token se revokuje, novi se izdaje
            stored.IsRevoked = true;

            var newAccessToken = tokenService.CreateToken(user);
            var newRefreshToken = tokenService.CreateRefreshToken();

            dbContext.RefreshTokens.Add(new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            await dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new LoginResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                Token = newAccessToken,
                Role = user.Role?.Name ?? string.Empty,
                RefreshToken = newRefreshToken,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(15)
            });
        }

        // ===================== REVOKE TOKEN (logout) =====================
        [Authorize]
        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke(
            [FromBody] RefreshRequestDto dto, CancellationToken cancellationToken = default)
        {
            var stored = await dbContext.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == dto.RefreshToken, cancellationToken);

            if (stored == null || stored.IsRevoked)
                return BadRequest("Token nije pronađen ili je već revokovan.");

            stored.IsRevoked = true;
            await dbContext.SaveChangesAsync(cancellationToken);
            return Ok(new { message = "Token uspješno revokovan." });
        }


        // ===================== HELPER =====================
        private async Task<bool> EmailExists(string email, CancellationToken cancellationToken)
        {
            return await dbContext.AppUsers
                .AnyAsync(x => x.Email == email, cancellationToken);
        }

    }
}