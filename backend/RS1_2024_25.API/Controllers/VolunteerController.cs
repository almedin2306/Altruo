using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RS1_2024_25.API.Controllers
{

    
    [Route("api/[controller]")]
    [ApiController]
    
   
    public class VolunteerController(ApplicationDbContext dbContext) : ControllerBase
    {
        [Authorize]
        [HttpGet("all")]

        public async Task<ActionResult<Volunteer[]>> GetAllVolunteers(CancellationToken cancellationToken)
        {
            var volunteers = await dbContext.AppUsers.Where(v => v.RoleId == 2).ToListAsync(cancellationToken);

            return Ok(volunteers);
        }


    }
}



