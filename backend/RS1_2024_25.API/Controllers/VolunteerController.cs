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
        public async Task<ActionResult<List<VolunteerDetailsDto>>> GetAllVolunteers(CancellationToken cancellationToken)
        {
            var volunteers = await dbContext.AppUsers
                .OfType<Volunteer>()
                .ToListAsync(cancellationToken);

            var result = volunteers.Select(v => new VolunteerDetailsDto
            {
                Id = v.Id,
                Email = v.Email,
                FirstName = v.FirstName,
                LastName = v.LastName,
                PhoneNumber = v.PhoneNumber,
                City = v.City,
                Country = v.Country,
                DateOfBirth = v.DateOfBirth,
                Gender = v.Gender,
                ProfilePicture = v.ProfilePicture != null && v.ProfilePicture.Length > 0
                                        ? Convert.ToBase64String(v.ProfilePicture)
                                        : null,
                DateOfRegistration = v.DateOfRegistration
            }).ToList();

            return Ok(result);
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

        // ─────────────────────────────────────────────────────────────────
        // Dostupni događaji za volontere — sa filterom, sortiranjem i searchom
        // GET /api/Volunteer/events?search=&categoryId=&city=&sortBy=soonest
        // ─────────────────────────────────────────────────────────────────
        [Authorize]
        [HttpGet("events")]
        public async Task<ActionResult<List<AvailableEventDto>>> GetAvailableEvents(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] string? city,
            [FromQuery] string sortBy = "soonest",
            CancellationToken cancellationToken = default)
        {
            var query = dbContext.Events
                .Include(e => e.EventCategory)
                .Include(e => e.Organizer)
                .Include(e => e.Tasks)
                .Include(e => e.EventLocations)
                .Where(e => e.Status == "active" && e.StartDate > DateTime.UtcNow)
                .AsQueryable();

            // ── Search: naziv događaja, organizacija ili lokacija ──
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(e =>
                    e.Name.ToLower().Contains(s) ||
                    (e.Organizer != null && e.Organizer.OrganizerName.ToLower().Contains(s)) ||
                    e.Location.ToLower().Contains(s));
            }

            // ── Filter po kategoriji ──
            if (categoryId.HasValue && categoryId > 0)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            // ── Filter po gradu ──
            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(e => e.Location.ToLower().Contains(city.Trim().ToLower()));

            // ── Sortiranje ──
            query = sortBy switch
            {
                "soonest" => query.OrderBy(e => e.StartDate),
                "furthest" => query.OrderByDescending(e => e.StartDate),
                "newest" => query.OrderByDescending(e => e.CreatedAt),
                _ => query.OrderBy(e => e.StartDate)
            };

            var events = await query.ToListAsync(cancellationToken);
            var eventIds = events.Select(e => e.ID).ToList();

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out var userId);

            // Jednim upitom dohvatamo sve aktivne prijave za ove evente
            var registrations = await dbContext.UserEvents
                .Where(ue => eventIds.Contains(ue.EventId) && ue.Status != "cancelled")
                .GroupBy(ue => ue.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count(), UserRegistered = g.Any(ue => ue.UserId == userId) })
                .ToListAsync(cancellationToken);

            var regLookup = registrations.ToDictionary(r => r.EventId);

            var result = events.Select(e =>
            {
                regLookup.TryGetValue(e.ID, out var reg);
                return new AvailableEventDto
                {
                    Id = e.ID,
                    Name = e.Name,
                    Description = e.Description,
                    Location = e.Location,
                    City = ExtractCity(e.Location),
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Status = e.Status,
                    CategoryName = e.EventCategory?.Name ?? "",
                    CategoryId = e.CategoryId,
                    OrganizerName = e.Organizer?.OrganizerName ?? "",
                    TaskCount = e.Tasks?.Count ?? 0,
                    TotalVolunteersNeeded = e.Tasks?.Sum(t => t.RequiredVolunteers) ?? 0,
                    RegisteredCount = reg?.Count ?? 0,
                    IsRegistered = reg?.UserRegistered ?? false,
                    EventLocation = e.EventLocations != null && e.EventLocations.Any()
                        ? new EventLocationDto
                        {
                            Name = e.EventLocations.First().Name,
                            Address = e.EventLocations.First().Address,
                            Latitude = e.EventLocations.First().Latitude,
                            Longitude = e.EventLocations.First().Longitude,
                            Description = e.EventLocations.First().Description
                        }
                        : null
                };
            }).ToList();

            return Ok(result);
        }

        // Sve kategorije — za dropdown filter na frontendu
        [Authorize]
        [HttpGet("events/categories")]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
        {
            var categories = await dbContext.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto { Id = c.ID, Name = c.Name })
                .ToListAsync(cancellationToken);

            return Ok(categories);
        }

        // Svi gradovi iz postojećih događaja — za dropdown filter
        [Authorize]
        [HttpGet("events/cities")]
        public async Task<ActionResult<List<string>>> GetEventCities(CancellationToken cancellationToken)
        {
            var locations = await dbContext.Events
                .Where(e => e.Status == "active" && e.StartDate > DateTime.UtcNow)
                .Select(e => e.Location)
                .Distinct()
                .ToListAsync(cancellationToken);

            // Izvuci grad iz formata "Grad, Detalji"
            var cities = locations
                .Select(l => l.Split(',').First().Trim())
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            return Ok(cities);
        }


        // ─────────────────────────────────────────────────────────────────
        // Admin: Ažurira podatke bilo kojeg volontera po ID-u
        // PUT /api/Volunteer/admin/{id}
        // ─────────────────────────────────────────────────────────────────
        [Authorize(Roles = "Admin")]
        [HttpPut("admin/{id}")]
        public async Task<ActionResult<VolunteerDetailsDto>> AdminUpdateVolunteer(
            int id, [FromBody] AdminUpdateVolunteerDto dto, CancellationToken cancellationToken)
        {
            var volunteer = await dbContext.AppUsers
                .OfType<Volunteer>()
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (volunteer == null)
                return NotFound("Volonter nije pronađen");

            // Provjera da novi email nije zauzet
            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != volunteer.Email)
            {
                var emailTaken = await dbContext.AppUsers
                    .AnyAsync(u => u.Email == dto.Email && u.Id != id, cancellationToken);
                if (emailTaken)
                    return BadRequest("Email adresa je već u upotrebi");
            }

            if (!string.IsNullOrEmpty(dto.Email)) volunteer.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.FirstName)) volunteer.FirstName = dto.FirstName;
            if (!string.IsNullOrEmpty(dto.LastName)) volunteer.LastName = dto.LastName;
            if (!string.IsNullOrEmpty(dto.PhoneNumber)) volunteer.PhoneNumber = dto.PhoneNumber;
            if (!string.IsNullOrEmpty(dto.City)) volunteer.City = dto.City;
            if (!string.IsNullOrEmpty(dto.Country)) volunteer.Country = dto.Country;
            if (!string.IsNullOrEmpty(dto.Gender)) volunteer.Gender = dto.Gender;
            if (dto.DateOfBirth.HasValue) volunteer.DateOfBirth = dto.DateOfBirth.Value;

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

        // ─────────────────────────────────────────────────────────────────
        // Admin: Briše bilo kojeg volontera po ID-u
        // DELETE /api/Volunteer/admin/{id}
        // ─────────────────────────────────────────────────────────────────
        [Authorize(Roles = "Admin")]
        [HttpDelete("admin/{id}")]
        public async Task<IActionResult> AdminDeleteVolunteer(int id, CancellationToken cancellationToken)
        {
            var volunteer = await dbContext.AppUsers
                .OfType<Volunteer>()
                .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

            if (volunteer == null)
                return NotFound("Volonter nije pronađen");

            // Brišemo sve vezane zapise kako bi izbjegli FK constraint greške
            var taskAssignments = dbContext.EventTaskAssignments.Where(e => e.VolunteerId == id);
            dbContext.EventTaskAssignments.RemoveRange(taskAssignments);

            var userEvents = dbContext.UserEvents.Where(e => e.UserId == id);
            dbContext.UserEvents.RemoveRange(userEvents);

            var userRatings = dbContext.UserRatings.Where(e => e.VolunteerId == id);
            dbContext.UserRatings.RemoveRange(userRatings);

            var recommendations = dbContext.Recommendations.Where(e => e.VolunteerId == id);
            dbContext.Recommendations.RemoveRange(recommendations);

            var feedbacks = dbContext.Feedbacks.Where(e => e.UserId == id);
            dbContext.Feedbacks.RemoveRange(feedbacks);

            var notifications = dbContext.Notifications.Where(e => e.UserId == id);
            dbContext.Notifications.RemoveRange(notifications);

            var achievements = dbContext.Achievements.Where(e => e.UserId == id);
            dbContext.Achievements.RemoveRange(achievements);

            var interests = dbContext.VolunteerInterests.Where(e => e.UserId == id);
            dbContext.VolunteerInterests.RemoveRange(interests);

            var refreshTokens = dbContext.RefreshTokens.Where(e => e.UserId == id);
            dbContext.RefreshTokens.RemoveRange(refreshTokens);

            dbContext.AppUsers.Remove(volunteer);
            await dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────────
        // Prijava volontera na event
        // POST /api/Volunteer/events/{eventId}/register
        // ─────────────────────────────────────────────────────────────────
        [Authorize]
        [HttpPost("events/{eventId}/register")]
        public async Task<IActionResult> RegisterForEvent(int eventId, CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            var ev = await dbContext.Events
                .Include(e => e.Tasks)
                .FirstOrDefaultAsync(e => e.ID == eventId, cancellationToken);

            if (ev == null)
                return NotFound("Događaj nije pronađen");

            if (ev.Status != "active")
                return BadRequest("Prijava nije moguća — događaj nije aktivan");

            if (ev.StartDate <= DateTime.UtcNow)
                return BadRequest("Prijava nije moguća — događaj je već počeo");

            // Provjera duplicate prijave (ignorišemo cancelled)
            var existing = await dbContext.UserEvents
                .FirstOrDefaultAsync(ue => ue.EventId == eventId && ue.UserId == userId && ue.Status != "cancelled", cancellationToken);

            if (existing != null)
                return Conflict("Već ste prijavljeni na ovaj događaj");

            // Provjera dostupnih mjesta
            var totalNeeded = ev.Tasks?.Sum(t => t.RequiredVolunteers) ?? 0;
            if (totalNeeded > 0)
            {
                var activeRegistrations = await dbContext.UserEvents
                    .CountAsync(ue => ue.EventId == eventId && ue.Status != "cancelled", cancellationToken);

                if (activeRegistrations >= totalNeeded)
                    return BadRequest("Nema više slobodnih mjesta za ovaj događaj");
            }

            dbContext.UserEvents.Add(new UserEvent
            {
                UserId = userId,
                EventId = eventId,
                Status = "signed_up",
                IsPresent = false
            });
            await dbContext.SaveChangesAsync(cancellationToken);

            return Ok(new { message = "Uspješno ste se prijavili na događaj" });
        }

        // ─────────────────────────────────────────────────────────────────
        // Odjava volontera sa eventa
        // DELETE /api/Volunteer/events/{eventId}/register
        // ─────────────────────────────────────────────────────────────────
        [Authorize]
        [HttpDelete("events/{eventId}/register")]
        public async Task<IActionResult> UnregisterFromEvent(int eventId, CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            // ExecuteUpdateAsync — direktan SQL UPDATE, bez fetch + change tracking
            var affected = await dbContext.UserEvents
                .Where(ue => ue.EventId == eventId && ue.UserId == userId && ue.Status != "cancelled")
                .ExecuteUpdateAsync(s => s.SetProperty(ue => ue.Status, "cancelled"), cancellationToken);

            if (affected == 0)
                return NotFound("Niste prijavljeni na ovaj događaj");

            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────────
        // Moji prijavljeni eventi — za početnu stranicu volontera
        // GET /api/Volunteer/events/registered
        // ─────────────────────────────────────────────────────────────────
        [Authorize]
        [HttpGet("events/registered")]
        public async Task<ActionResult<List<AvailableEventDto>>> GetMyRegisteredEvents(CancellationToken cancellationToken)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized("Nevažeći token");

            var events = await dbContext.Events
                .Include(e => e.EventCategory)
                .Include(e => e.Organizer)
                .Include(e => e.Tasks)
                .Include(e => e.EventLocations)
                .Where(e => dbContext.UserEvents
                    .Any(ue => ue.EventId == e.ID && ue.UserId == userId && ue.Status == "signed_up"))
                .OrderBy(e => e.StartDate)
                .ToListAsync(cancellationToken);

            var result = events.Select(e => new AvailableEventDto
            {
                Id = e.ID,
                Name = e.Name,
                Description = e.Description,
                Location = e.Location,
                City = ExtractCity(e.Location),
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Status = e.Status,
                CategoryName = e.EventCategory?.Name ?? "",
                CategoryId = e.CategoryId,
                OrganizerName = e.Organizer?.OrganizerName ?? "",
                TaskCount = e.Tasks?.Count ?? 0,
                TotalVolunteersNeeded = e.Tasks?.Sum(t => t.RequiredVolunteers) ?? 0,
                IsRegistered = true,
                EventLocation = e.EventLocations != null && e.EventLocations.Any()
                    ? new EventLocationDto
                    {
                        Name = e.EventLocations.First().Name,
                        Address = e.EventLocations.First().Address,
                        Latitude = e.EventLocations.First().Latitude,
                        Longitude = e.EventLocations.First().Longitude,
                        Description = e.EventLocations.First().Description
                    }
                    : null
            }).ToList();

            return Ok(result);
        }

        private static string ExtractCity(string location)
        {
            if (string.IsNullOrWhiteSpace(location)) return "";
            return location.Split(',').First().Trim();
        }

    }
}