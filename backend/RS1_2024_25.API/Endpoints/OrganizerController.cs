//using Microsoft.AspNetCore.Mvc;
//using RS1_2024_25.API.Data;
//using RS1_2024_25.API.Data.Models;
//using System.Threading.Tasks;

//namespace RS1_2024_25.API.Controllers
//{
//    [ApiController]
//    [Route("api/organizers")]
//    public class OrganizerController : ControllerBase
//    {
//        private readonly ApplicationDbContext _db;

//        public OrganizerController(ApplicationDbContext db)
//        {
//            _db = db;
//        }

//        [HttpPost("register")]
//        public async Task<IActionResult> RegisterOrganizer([FromBody] OrganizerRegistrationRequest request)
//        {
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }
             
//            var organizer = new Organizer
//            {
//                Username = request.Username,
//                Email = request.Email,
//                PasswordHash = request.Password, // Make sure to hash the password
//                FirstName = request.FirstName,
//                LastName = request.LastName,
//                PhoneNumber = request.PhoneNumber,
//                OrganizationName = request.OrganizationName,
//                Status = "Pending" // Default status
//            };

//            _db.Organizers.Add(organizer);
//            await _db.SaveChangesAsync();

//            var response = new OrganizerRegistrationResponse
//            {
//                OrganizerId = organizer.ID,
//                Username = organizer.Username,
//                OrganizationName = organizer.OrganizationName,
//                Status = organizer.Status
//            };

//            return Ok(response);
//        }
//    }

//    public class OrganizerRegistrationRequest
//    {
//        public string Username { get; set; }
//        public string Email { get; set; }
//        public string Password { get; set; }
//        public string FirstName { get; set; }
//        public string LastName { get; set; }
//        public string PhoneNumber { get; set; }
//        public string OrganizationName { get; set; }
     
//    }

//    public class OrganizerRegistrationResponse
//    {
//        public int OrganizerId { get; set; }
//        public string Username { get; set; }
//        public string OrganizationName { get; set; }
//        public string Status { get; set; }
//    }
//}
