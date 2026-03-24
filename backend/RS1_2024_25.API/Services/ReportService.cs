using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs.Report;
using System.Globalization;
using RS1_2024_25.API.Helper;


namespace RS1_2024_25.API.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== ORGANIZER REPORT ====================

        public virtual async Task<OrganizerReportDto> GetOrganizerReportAsync(int organizerId)
        {
            var report = new OrganizerReportDto();

            // Get all events for this organizer
            var events = await _context.Events
                .Include(e => e.EventCategory)
                .Where(e => e.OrganizerId == organizerId)
                .ToListAsync();

            var eventIds = events.Select(e => e.ID).ToList();

            // Count volunteers per event (from UserEvents)
            var volunteerCounts = await _context.UserEvents
                .Where(ue => eventIds.Contains(ue.EventId))
                .GroupBy(ue => ue.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count);

            // Count tasks per event
            var taskCounts = await _context.MyTasks
                .Where(t => eventIds.Contains(t.EventId))
                .GroupBy(t => t.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count);

            // Total unique volunteers across all organizer events
            var totalUniqueVolunteers = await _context.UserEvents
                .Where(ue => eventIds.Contains(ue.EventId))
                .Select(ue => ue.UserId)
                .Distinct()
                .CountAsync();

            // Calculate hours per event (difference between start and end)
            int totalHours = 0;
            var eventDetails = new List<EventReportDetailDto>();

            foreach (var ev in events)
            {
                int hours = MyExtensionMethods.CalculateEventHours(ev.StartDate, ev.EndDate);
                totalHours += hours;

                volunteerCounts.TryGetValue(ev.ID, out int volCount);
                taskCounts.TryGetValue(ev.ID, out int tskCount);

                eventDetails.Add(new EventReportDetailDto
                {
                    Title = ev.Name,
                    Location = ev.Location,
                    Type = ev.EventCategory?.Name ?? "Nepoznato",
                    Description = ev.Description ?? "",
                    Volunteers = volCount,
                    Hours = hours,
                    Tasks = tskCount,
                    Status = ev.Status,
                    StartDate = ev.StartDate
                });
            }

            report.Summary = new OrganizerSummaryDto
            {
                TotalEvents = events.Count,
                TotalVolunteers = totalUniqueVolunteers,
                TotalHours = totalHours
            };

            report.Events = eventDetails.OrderByDescending(e => e.StartDate).ToList();

            // Monthly activity (last 12 months)
            var monthlyActivity = new OrganizerMonthlyActivityDto();
            var now = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                var date = now.AddMonths(-i);
                var label = date.ToString("MMM yyyy", CultureInfo.CurrentCulture);
                monthlyActivity.Labels.Add(label);

                var eventsInMonth = events.Count(e => e.StartDate.Year == date.Year && e.StartDate.Month == date.Month);
                monthlyActivity.EventCounts.Add(eventsInMonth);

                var volunteersInMonth = await _context.UserEvents
                    .Where(ue => eventIds.Contains(ue.EventId))
                    .Join(_context.Events,
                        ue => ue.EventId,
                        e => e.ID,
                        (ue, e) => new { ue.UserId, e.StartDate })
                    .Where(x => x.StartDate.Year == date.Year && x.StartDate.Month == date.Month)
                    .Select(x => x.UserId)
                    .Distinct()
                    .CountAsync();

                monthlyActivity.VolunteerCounts.Add(volunteersInMonth);
            }

            report.MonthlyActivity = monthlyActivity;

            return report;
        }

        // ==================== ADMIN PLATFORM REPORT ====================

        public virtual async Task<AdminReportDto> GetAdminReportAsync()
        {
            var report = new AdminReportDto();

            // --- Summary ---
            var totalOrgs = await _context.AppUsers.CountAsync(u => u.RoleId == 2);
            var totalVols = await _context.AppUsers.CountAsync(u => u.RoleId == 3);
            var totalEvents = await _context.Events.CountAsync();
            var activeEvents = await _context.Events.CountAsync(e => e.Status == "active");
            var completedEvents = await _context.Events.CountAsync(e => e.Status == "completed");
            var pendingOrgs = await _context.AppUsers.OfType<Organizer>()
                .CountAsync(o => o.Status == "pending");

            // Total hours: sum of all event durations
            var allEvents = await _context.Events.ToListAsync();
            int totalHours = allEvents.Sum(e => MyExtensionMethods.CalculateEventHours(e.StartDate, e.EndDate));

            report.Summary = new AdminPlatformSummaryDto
            {
                TotalOrganizations = totalOrgs,
                TotalVolunteers = totalVols,
                TotalEvents = totalEvents,
                TotalHoursLogged = totalHours,
                ActiveEvents = activeEvents,
                CompletedEvents = completedEvents,
                PendingOrganizations = pendingOrgs
            };

            // --- Top Organizers ---
            var topOrganizers = await _context.Events
                .GroupBy(e => e.OrganizerId)
                .Select(g => new
                {
                    OrganizerId = g.Key,
                    EventCount = g.Count()
                })
                .OrderByDescending(x => x.EventCount)
                .Take(5)
                .ToListAsync();

            foreach (var to in topOrganizers)
            {
                var organizer = await _context.AppUsers.OfType<Organizer>()
                    .FirstOrDefaultAsync(o => o.Id == to.OrganizerId);

                if (organizer == null) continue;

                var orgEventIds = await _context.Events
                    .Where(e => e.OrganizerId == to.OrganizerId)
                    .Select(e => e.ID)
                    .ToListAsync();

                var totalVol = await _context.UserEvents
                    .Where(ue => orgEventIds.Contains(ue.EventId))
                    .Select(ue => ue.UserId)
                    .Distinct()
                    .CountAsync();

                report.TopOrganizers.Add(new TopOrganizerDto
                {
                    OrganizerId = organizer.Id,
                    OrganizerName = organizer.OrganizerName,
                    Email = organizer.Email,
                    EventCount = to.EventCount,
                    TotalVolunteers = totalVol
                });
            }

            // --- Top Volunteers ---
            var topVolunteers = await _context.UserEvents
                .GroupBy(ue => ue.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    EventsCount = g.Count()
                })
                .OrderByDescending(x => x.EventsCount)
                .Take(5)
                .ToListAsync();

            foreach (var tv in topVolunteers)
            {
                var volunteer = await _context.AppUsers.OfType<Volunteer>()
                    .FirstOrDefaultAsync(v => v.Id == tv.UserId);

                if (volunteer == null) continue;

                // Calculate total hours for this volunteer
                var volEventIds = await _context.UserEvents
                    .Where(ue => ue.UserId == tv.UserId)
                    .Select(ue => ue.EventId)
                    .ToListAsync();

                var volEvents = await _context.Events
                    .Where(e => volEventIds.Contains(e.ID))
                    .ToListAsync();

                int volHours = volEvents.Sum(e => MyExtensionMethods.CalculateEventHours(e.StartDate, e.EndDate));

                report.TopVolunteers.Add(new TopVolunteerDto
                {
                    VolunteerId = volunteer.Id,
                    FullName = $"{volunteer.FirstName} {volunteer.LastName}",
                    Email = volunteer.Email,
                    EventsParticipated = tv.EventsCount,
                    TotalHours = volHours
                });
            }

            // --- Category Distribution ---
            var categories = await _context.Events
                .Include(e => e.EventCategory)
                .GroupBy(e => e.EventCategory!.Name)
                .Select(g => new CategoryDistributionDto
                {
                    CategoryName = g.Key ?? "Uncategorized",
                    EventCount = g.Count()
                })
                .OrderByDescending(c => c.EventCount)
                .ToListAsync();

            report.CategoryDistribution = categories;

            // --- Event Status Distribution ---
            var statusDist = await _context.Events
                .GroupBy(e => e.Status)
                .Select(g => new EventStatusDistributionDto
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            report.EventStatusDistribution = statusDist;

            // --- Monthly Activity ---
            var monthlyActivity = new PlatformMonthlyActivityDto();
            var now = DateTime.Now;

            var orgsByYearMonth = await _context.AppUsers
                .Where(u => u.RoleId == 2)
                .GroupBy(u => new { u.DateOfRegistration.Year, u.DateOfRegistration.Month })
                .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                .ToDictionaryAsync(g => g.Key, g => g.Count);

            var volsByYearMonth = await _context.AppUsers
                .Where(u => u.RoleId == 3)
                .GroupBy(u => new { u.DateOfRegistration.Year, u.DateOfRegistration.Month })
                .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                .ToDictionaryAsync(g => g.Key, g => g.Count);

            var eventsByYearMonth = await _context.Events
                .GroupBy(e => new { e.StartDate.Year, e.StartDate.Month })
                .Select(g => new { Key = g.Key.Year + "-" + g.Key.Month, Count = g.Count() })
                .ToDictionaryAsync(g => g.Key, g => g.Count);

            for (int i = 11; i >= 0; i--)
            {
                var date = now.AddMonths(-i);
                var key = date.Year + "-" + date.Month;
                var label = date.ToString("MMM yyyy", CultureInfo.CurrentCulture);

                monthlyActivity.Labels.Add(label);
                monthlyActivity.NewOrganizations.Add(orgsByYearMonth.ContainsKey(key) ? orgsByYearMonth[key] : 0);
                monthlyActivity.NewVolunteers.Add(volsByYearMonth.ContainsKey(key) ? volsByYearMonth[key] : 0);
                monthlyActivity.NewEvents.Add(eventsByYearMonth.ContainsKey(key) ? eventsByYearMonth[key] : 0);
            }

            report.MonthlyActivity = monthlyActivity;

            // --- Recent Events ---
            var recentEvents = await _context.Events
                .Include(e => e.Organizer)
                .OrderByDescending(e => e.CreatedAt)
                .Take(10)
                .Select(e => new RecentEventDto
                {
                    Id = e.ID,
                    Name = e.Name,
                    OrganizerName = ((Organizer)e.Organizer!).OrganizerName,
                    Status = e.Status,
                    StartDate = e.StartDate,
                    Location = e.Location
                })
                .ToListAsync();

            report.RecentEvents = recentEvents;

            return report;
        }
    }
}