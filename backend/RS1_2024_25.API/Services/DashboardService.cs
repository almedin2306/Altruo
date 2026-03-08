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
                .Join(_context.AppUsers,
                      eventGroup => eventGroup.OrganizerId,
                      user => user.Id,
                      (eventGroup, user) => new ActiveOrganizerDto
                      {
                          OrganizerName = user.Email, 
                          Email = user.Email,
                          EventCount = eventGroup.EventCount
                      })
                .ToListAsync();

            return activeOrgs;
        }

        public virtual async Task<ChartDataDto> GetChartDataAsync(string type)
        {
            var monthlyData = new Dictionary<int, int>();

            switch (type.ToLower())
            {
                case "organizations":
                    monthlyData = await _context.AppUsers
                        .Where(u => u.RoleId == 2)
                        .GroupBy(u => u.DateOfRegistration.Month)
                        .ToDictionaryAsync(g => g.Key, g => g.Count());
                    break;
                case "volunteers":
                    monthlyData = await _context.AppUsers
                        .Where(u => u.RoleId == 3)
                        .GroupBy(u => u.DateOfRegistration.Month)
                        .ToDictionaryAsync(g => g.Key, g => g.Count());
                    break;
                case "events":
                    monthlyData = await _context.Events
                        .GroupBy(e => e.StartDate.Month)
                        .ToDictionaryAsync(g => g.Key, g => g.Count());
                    break;
            }

            var chartData = new ChartDataDto();
            var monthNames = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames;

            for (int i = 1; i <= 12; i++)
            {
                chartData.Labels.Add(monthNames[i - 1]);
                chartData.Data.Add(monthlyData.ContainsKey(i) ? monthlyData[i] : 0);
            }

            return chartData;
        }
    }
}
