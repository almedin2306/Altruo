using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Data;

namespace RS1_2024_25.API.Controllers
{
    [ApiController]
    [Route("api/seed")]
    public class SeedController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public SeedController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            await SeedData.Initialize(_db);
            return Ok(new
            {
                message = "Seed završen uspješno. Provjeri konzolu za detalje.",
                timestamp = DateTime.UtcNow
            });
        }
    }
}