using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Claims;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VolunteerController(ApplicationDbContext dbContext) : ControllerBase
    {
        // Samo Admin može vidjeti sve volontere
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<ActionResult<List<Volunteer>>> GetAllVolunteers(CancellationToken cancellationToken)
        {
            var volunteers = await dbContext.AppUsers
                .OfType<Volunteer>()
                .ToListAsync(cancellationToken);

            return Ok(volunteers);
        }

        // Dohvata profil trenutno ulogovanog volontera
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<VolunteerDetailsDto>> GetMyProfile(CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            var volunteer = await dbContext.AppUsers
                .OfType<Volunteer>()
                .FirstOrDefaultAsync(v => v.Id == userId, cancellationToken);

            if (volunteer == null)
                return NotFound("Volonter nije pronađen");

            string? profilePictureBase64 = null;
            if (volunteer.ProfilePicture != null && volunteer.ProfilePicture.Length > 0)
                profilePictureBase64 = Convert.ToBase64String(volunteer.ProfilePicture);

            return Ok(new VolunteerDetailsDto
            {
                Id = volunteer.Id,
                Email = volunteer.Email,
                FirstName = volunteer.FirstName,
                LastName = volunteer.LastName,
                PhoneNumber = volunteer.PhoneNumber,
                City = volunteer.City,
                Country = volunteer.Country,
                DateOfBirth = volunteer.DateOfBirth,
                Gender = volunteer.Gender,
                ProfilePicture = profilePictureBase64,
                DateOfRegistration = volunteer.DateOfRegistration
            });
        }

        // Ažurira profil trenutno ulogovanog volontera
        [Authorize]
        [HttpPut("update")]
        public async Task<ActionResult<VolunteerDetailsDto>> UpdateProfile(
            [FromBody] UpdateVolunteerDto dto, CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            var volunteer = await dbContext.AppUsers
                .OfType<Volunteer>()
                .FirstOrDefaultAsync(v => v.Id == userId, cancellationToken);

            if (volunteer == null)
                return NotFound("Volonter nije pronađen");

            // Provjera da novi email nije zauzet od strane drugog korisnika
            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != volunteer.Email)
            {
                var emailTaken = await dbContext.AppUsers
                    .AnyAsync(u => u.Email == dto.Email && u.Id != userId, cancellationToken);
                if (emailTaken)
                    return BadRequest("Email adresa je već u upotrebi");
            }

            // Ažuriranje polja samo ako su proslijeđena
            if (!string.IsNullOrEmpty(dto.Email)) volunteer.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.FirstName)) volunteer.FirstName = dto.FirstName;
            if (!string.IsNullOrEmpty(dto.LastName)) volunteer.LastName = dto.LastName;
            if (!string.IsNullOrEmpty(dto.PhoneNumber)) volunteer.PhoneNumber = dto.PhoneNumber;
            if (!string.IsNullOrEmpty(dto.City)) volunteer.City = dto.City;
            if (!string.IsNullOrEmpty(dto.Country)) volunteer.Country = dto.Country;
            if (!string.IsNullOrEmpty(dto.Gender)) volunteer.Gender = dto.Gender;
            if (dto.DateOfBirth.HasValue) volunteer.DateOfBirth = dto.DateOfBirth.Value;

            if (!string.IsNullOrEmpty(dto.ProfilePicture))
            {
                try { volunteer.ProfilePicture = Convert.FromBase64String(dto.ProfilePicture); }
                catch (FormatException) { return BadRequest("Nevažeći format slike (base64)"); }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            string? profilePictureBase64 = null;
            if (volunteer.ProfilePicture != null && volunteer.ProfilePicture.Length > 0)
                profilePictureBase64 = Convert.ToBase64String(volunteer.ProfilePicture);

            return Ok(new VolunteerDetailsDto
            {
                Id = volunteer.Id,
                Email = volunteer.Email,
                FirstName = volunteer.FirstName,
                LastName = volunteer.LastName,
                PhoneNumber = volunteer.PhoneNumber,
                City = volunteer.City,
                Country = volunteer.Country,
                DateOfBirth = volunteer.DateOfBirth,
                Gender = volunteer.Gender,
                ProfilePicture = profilePictureBase64,
                DateOfRegistration = volunteer.DateOfRegistration
            });
        }

        // Briše profil trenutno ulogovanog volontera
        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteProfile(CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            var volunteer = await dbContext.AppUsers
                .OfType<Volunteer>()
                .FirstOrDefaultAsync(v => v.Id == userId, cancellationToken);

            if (volunteer == null)
                return NotFound("Volonter nije pronađen");

            dbContext.AppUsers.Remove(volunteer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}