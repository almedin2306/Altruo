using RS1_2024_25.API.Data;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace RS1_2024_25.API.Services
{
    public class DashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public virtual async Task<DashboardCountsDto> GetDashboardCountsAsync()
        {
            var organizationsCount = await _context.AppUsers.CountAsync(u => u.RoleId == 2);
            var volunteersCount = await _context.AppUsers.CountAsync(u => u.RoleId == 3);
            var eventsCount = await _context.Events.CountAsync();

            return new DashboardCountsDto
            {
                Organizations = organizationsCount,
                Volunteers = volunteersCount,
                Events = eventsCount
            };
        }

        public virtual async Task<IEnumerable<ActiveOrganizerDto>> GetActiveOrganizationsAsync()
        {
            var activeOrgs = await _context.Events
                .GroupBy(e => e.OrganizerId)
                .Select(g => new {
                    OrganizerId = g.Key,
                    EventCount = g.Count()
                })
                .OrderByDescending(x => x.EventCount)
                .Take(5)
                .Join(_context.Set<Organizer>(),
                      eventGroup => eventGroup.OrganizerId,
                      organizer => organizer.Id,
                      (eventGroup, organizer) => new ActiveOrganizerDto
                      {
                          OrganizerName = organizer.OrganizerName,
                          Email = organizer.Email,
                          EventCount = eventGroup.EventCount
                      })
                .ToListAsync();

            return activeOrgs;
        }

        public virtual async Task<ChartDataDto> GetChartDataAsync(string type)
        {
            var monthlyData = new Dictionary<string, int>();

            switch (type.ToLower())
            {
                case "organizations":
                    monthlyData = await _context.AppUsers
                        .Where(u => u.RoleId == 2)
                        .GroupBy(u => new { u.DateOfRegistration.Year, u.DateOfRegistration.Month })
                        .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                        .ToDictionaryAsync(g => g.Key, g => g.Count);
                    break;
                case "volunteers":
                    monthlyData = await _context.AppUsers
                        .Where(u => u.RoleId == 3)
                        .GroupBy(u => new { u.DateOfRegistration.Year, u.DateOfRegistration.Month })
                        .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                        .ToDictionaryAsync(g => g.Key, g => g.Count);
                    break;
                case "events":
                    monthlyData = await _context.Events
                        .GroupBy(e => new { e.StartDate.Year, e.StartDate.Month })
                        .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                        .ToDictionaryAsync(g => g.Key, g => g.Count);
                    break;
            }

            var chartData = new ChartDataDto();
            var now = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                var date = now.AddMonths(-i);
                var key = date.Year + "-" + date.Month;
                var label = date.ToString("MMM yyyy", CultureInfo.CurrentCulture);

                chartData.Labels.Add(label);
                chartData.Data.Add(monthlyData.ContainsKey(key) ? monthlyData[key] : 0);
            }

            return chartData;
        }
    }
}