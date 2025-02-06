using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs; // We'll create a DTO for Organizer listing

namespace RS1_2024_25.API.Controllers
{
    
       

[Route("api/[controller]")]
    [ApiController]
    public class OrganizersController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public OrganizersController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<OrganizerPagedResultDto>> GetAllOrganizers(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 5,
    [FromQuery] string? status = null,
    [FromQuery] string? city = null,
    [FromQuery] string? search = null, // new param for live search
    CancellationToken cancellationToken = default)
        {
            // 1) Start a query for Organizer objects
            var query = _dbContext.AppUsers
                .OfType<Organizer>()
                .AsQueryable();

            // 2) Filter by status if provided
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            // 3) Filter by city if provided
            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(o => o.City == city);
            }

            // 4) Live Search (case-insensitive) on OrganizerName OR PhoneNumber
            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(o =>
                    o.OrganizerName.ToLower().Contains(lowerSearch)
                    || o.PhoneNumber.ToLower().Contains(lowerSearch)
                );
            }

            // 5) Count total after filters
            var totalCount = await query.CountAsync(cancellationToken);

            // 6) Apply pagination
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

            // 7) Return paged result
            var result = new OrganizerPagedResultDto
            {
                Data = organizers,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return Ok(result);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganizer(int id, [FromBody] OrganizerUpdateDto updateDto, CancellationToken cancellationToken = default)
        {
            var organizer = await _dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (organizer == null)
                return NotFound("Organizer not found.");

            // Update fields
            organizer.OrganizerName = updateDto.OrganizerName;
            organizer.City = updateDto.City;
            organizer.PhoneNumber = updateDto.PhoneNumber;
            organizer.Status = updateDto.Status;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganizer(int id, CancellationToken cancellationToken = default)
        {
            var organizer = await _dbContext.AppUsers
                .OfType<Organizer>()
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

            if (organizer == null)
                return NotFound("Organizer not found.");

            _dbContext.AppUsers.Remove(organizer);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }


    }
}
