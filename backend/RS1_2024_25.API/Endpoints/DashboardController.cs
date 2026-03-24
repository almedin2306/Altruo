using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RS1_2024_25.API.Services;

namespace RS1_2024_25.API.Endpoints
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("counts")]
        public async Task<IActionResult> GetCounts()
        {
            var counts = await _dashboardService.GetDashboardCountsAsync();
            return Ok(counts);
        }

        [HttpGet("active-organizations")]
        public async Task<IActionResult> GetActiveOrganizations()
        {
            var orgs = await _dashboardService.GetActiveOrganizationsAsync();
            return Ok(orgs);
        }

        [HttpGet("chart/{type}")]
        public async Task<IActionResult> GetChartData(string type)
        {
            if (string.IsNullOrEmpty(type))
            {
                return BadRequest("Chart type must be provided.");
            }
            var chartData = await _dashboardService.GetChartDataAsync(type);
            return Ok(chartData);
        }
    }
}
