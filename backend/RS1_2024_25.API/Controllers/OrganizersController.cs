using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Helper;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Svi endpointi zahtijevaju login
    public class OrganizersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public OrganizersController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Admin vidi sve organizatore
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<OrganizerPagedResultDto>> GetAllOrganizers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 5,
            [FromQuery] string? status = null,
            [FromQuery] string? city = null,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.AppUsers
                .OfType<Organizer>()
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            if (!string.IsNullOrEmpty(city))
                query = query.Where(o => o.City.ToLower().Contains(city.ToLower()));

            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                var noSpaceSearch = lowerSearch.Replace(" ", "");
                query = query.Where(o =>
                    o.OrganizerName.ToLower().Contains(lowerSearch)
                    || o.PhoneNumber.ToLower().Replace(" ", "").Contains(noSpaceSearch)
                );
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var organizers = await query
                .OrderBy(o => o.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrganizerListDto
                {
                    Id = o.Id,
                    OrganizerName = o.OrganizerName,
                    City = o.City,
                    PhoneNumber = o.PhoneNumber,
                    Status = o.Status
                })
                .ToListAsync(cancellationToken);

            var result = new OrganizerPagedResultDto
            {
                Data = organizers,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return Ok(result);
        }

        // Samo Admin može mijenjati organizatora
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganizer(int id, [FromBody] OrganizerUpdateDto updateDto, CancellationToken cancellationToken = default)
        {
            var organizer = await _dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (organizer == null)
                return NotFound("Organizer not found.");

            // --- State machine validation ---
            if (!DomainConstants.OrganizerStatus.IsTransitionAllowed(organizer.Status, updateDto.Status))
            {
                return BadRequest(
                    $"Status transition from '{organizer.Status}' to '{updateDto.Status}' is not allowed. " +
                    $"Allowed transitions from '{organizer.Status}': " +
                    $"{string.Join(", ", DomainConstants.OrganizerStatus.AllowedTransitions.GetValueOrDefault(organizer.Status, Array.Empty<string>()))}.");
            }

            organizer.OrganizerName = updateDto.OrganizerName;
            organizer.City = updateDto.City;
            organizer.PhoneNumber = updateDto.PhoneNumber;
            organizer.Status = updateDto.Status;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return NoContent();
        }

        // Samo Admin može brisati organizatora
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganizer(int id, CancellationToken cancellationToken = default)
        {
            var organizer = await _dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (organizer == null)
                return NotFound("Organizer not found.");

            // Full recursive cleanup of all child records + organizer itself
            await Helper.OrganizerCleanupHelper.CleanupAndRemoveOrganizer(_dbContext, id, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return NoContent();
        }
    }
}