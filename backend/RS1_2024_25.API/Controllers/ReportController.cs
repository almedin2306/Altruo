using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Services;
using System.Security.Claims;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportController(ReportService reportService)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Get report for the currently logged-in organizer
        /// </summary>
        [Authorize(Roles = "Organizer")]
        [HttpGet("organizer")]
        public async Task<IActionResult> GetOrganizerReport()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int organizerId))
            {
                return Unauthorized("Could not determine user identity.");
            }

            var report = await _reportService.GetOrganizerReportAsync(organizerId);
            return Ok(report);
        }

        /// <summary>
        /// Get report for a specific organizer by ID (admin use)
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("organizer/{organizerId}")]
        public async Task<IActionResult> GetOrganizerReportById(int organizerId)
        {
            var report = await _reportService.GetOrganizerReportAsync(organizerId);
            return Ok(report);
        }

        /// <summary>
        /// Get platform-wide admin report
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("admin")]
        public async Task<IActionResult> GetAdminReport()
        {
            var report = await _reportService.GetAdminReportAsync();
            return Ok(report);
        }
    }
}