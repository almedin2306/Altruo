using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs.Report;
using System.Globalization;
using RS1_2024_25.API.Helper;
using RS1_2024_25.API.Validators;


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

            // ──────────────────────────────────────────────────────────────
            // FIX #1: Monthly activity
            // BEFORE: for loop with CountAsync() per month = 12 SQL queries
            // AFTER:  single GroupBy query, dictionary lookup in memory
            // ──────────────────────────────────────────────────────────────

            var monthlyActivity = new OrganizerMonthlyActivityDto();
            var now = DateTime.Now;

            // SINGLE QUERY: get distinct volunteer counts grouped by year+month
            var monthlyVolunteerCounts = await _context.UserEvents
                .Where(ue => eventIds.Contains(ue.EventId))
                .Join(_context.Events,
                    ue => ue.EventId,
                    e => e.ID,
                    (ue, e) => new { ue.UserId, e.StartDate })
                .GroupBy(x => new { x.StartDate.Year, x.StartDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Select(x => x.UserId).Distinct().Count()
                })
                .ToDictionaryAsync(
                    x => $"{x.Year}-{x.Month}",
                    x => x.Count
                );

            for (int i = 11; i >= 0; i--)
            {
                var date = now.AddMonths(-i);
                var label = date.ToString("MMM yyyy", CultureInfo.CurrentCulture);
                monthlyActivity.Labels.Add(label);

                // In-memory lookup — events were already loaded above
                var eventsInMonth = events.Count(e =>
                    e.StartDate.Year == date.Year && e.StartDate.Month == date.Month);
                monthlyActivity.EventCounts.Add(eventsInMonth);

                // In-memory dictionary lookup instead of CountAsync()
                var key = $"{date.Year}-{date.Month}";
                monthlyVolunteerCounts.TryGetValue(key, out int volunteersInMonth);
                monthlyActivity.VolunteerCounts.Add(volunteersInMonth);
            }

            report.MonthlyActivity = monthlyActivity;

            return report;
        }

        // ==================== ADMIN PLATFORM REPORT ====================

        public virtual async Task<AdminReportDto> GetAdminReportAsync()
        {
            var report = new AdminReportDto();

            // ──────────────────────────────────────────────────────────────
            // BONUS FIX: Summary section
            // BEFORE: 7 separate CountAsync() + full ToListAsync of all events
            // AFTER:  grouped counts + lightweight date-only projection
            // ──────────────────────────────────────────────────────────────

            // Single query for role-based user counts
            var roleCounts = await _context.AppUsers
                .GroupBy(u => u.RoleId)
                .Select(g => new { RoleId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.RoleId, x => x.Count);

            var totalOrgs = roleCounts.GetValueOrDefault(2, 0);
            var totalVols = roleCounts.GetValueOrDefault(3, 0);

            // Single query for event status counts (reused later for EventStatusDistribution)
            var eventStatusCounts = await _context.Events
                .GroupBy(e => e.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var totalEvents = eventStatusCounts.Values.Sum();
            var activeEvents = eventStatusCounts.GetValueOrDefault(DomainConstants.EventStatus.Active, 0);
            var completedEvents = eventStatusCounts.GetValueOrDefault(DomainConstants.EventStatus.Completed, 0);

            var pendingOrgs = await _context.AppUsers.OfType<Organizer>()
                .CountAsync(o => o.Status == DomainConstants.OrganizerStatus.Pending);

            // Lightweight projection: fetch only dates, not full entities with Image blobs
            var eventDates = await _context.Events
                .Select(e => new { e.StartDate, e.EndDate })
                .ToListAsync();

            int totalHours = eventDates.Sum(e =>
                MyExtensionMethods.CalculateEventHours(e.StartDate, e.EndDate));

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

            // ──────────────────────────────────────────────────────────────
            // FIX #2: Top Organizers
            // BEFORE: foreach with 3 queries per organizer × 5 = 15 queries
            // AFTER:  single joined + grouped query = 1 query
            // ──────────────────────────────────────────────────────────────

            report.TopOrganizers = await _context.Events
                .Join(
                    _context.AppUsers.OfType<Organizer>(),
                    e => e.OrganizerId,
                    o => o.Id,
                    (e, o) => new { Event = e, Organizer = o }
                )
                .GroupBy(x => new
                {
                    x.Organizer.Id,
                    x.Organizer.OrganizerName,
                    x.Organizer.Email
                })
                .Select(g => new TopOrganizerDto
                {
                    OrganizerId = g.Key.Id,
                    OrganizerName = g.Key.OrganizerName,
                    Email = g.Key.Email,
                    EventCount = g.Count(),
                    // Correlated subquery — EF translates this to a single SQL subselect
                    TotalVolunteers = _context.UserEvents
                        .Where(ue => _context.Events
                            .Where(e => e.OrganizerId == g.Key.Id)
                            .Select(e => e.ID)
                            .Contains(ue.EventId))
                        .Select(ue => ue.UserId)
                        .Distinct()
                        .Count()
                })
                .OrderByDescending(x => x.EventCount)
                .Take(5)
                .ToListAsync();

            // ──────────────────────────────────────────────────────────────
            // FIX #3: Top Volunteers
            // BEFORE: foreach with 3 queries per volunteer × 5 = 15 queries
            // AFTER:  3 batch queries + in-memory assembly = 3 queries total
            // ──────────────────────────────────────────────────────────────

            // Step 1: Get top 5 volunteer IDs + event counts (1 query)
            var topVolunteerData = await _context.UserEvents
                .GroupBy(ue => ue.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    EventsCount = g.Count()
                })
                .OrderByDescending(x => x.EventsCount)
                .Take(5)
                .ToListAsync();

            var topVolunteerIds = topVolunteerData.Select(x => x.UserId).ToList();

            // Step 2: Batch-fetch volunteer details (1 query)
            var volunteerDetails = await _context.AppUsers.OfType<Volunteer>()
                .Where(v => topVolunteerIds.Contains(v.Id))
                .ToDictionaryAsync(v => v.Id);

            // Step 3: Batch-fetch event dates for all top volunteers (1 query)
            var volunteerEventDates = await _context.UserEvents
                .Where(ue => topVolunteerIds.Contains(ue.UserId))
                .Join(_context.Events,
                    ue => ue.EventId,
                    e => e.ID,
                    (ue, e) => new { ue.UserId, e.StartDate, e.EndDate })
                .ToListAsync();

            var volunteerHoursDict = volunteerEventDates
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(e =>
                        MyExtensionMethods.CalculateEventHours(e.StartDate, e.EndDate))
                );

            // Step 4: Pure in-memory assembly — zero additional queries
            foreach (var tv in topVolunteerData)
            {
                if (!volunteerDetails.TryGetValue(tv.UserId, out var volunteer))
                    continue;

                volunteerHoursDict.TryGetValue(tv.UserId, out int volHours);

                report.TopVolunteers.Add(new TopVolunteerDto
                {
                    VolunteerId = volunteer.Id,
                    FullName = $"{volunteer.FirstName} {volunteer.LastName}",
                    Email = volunteer.Email,
                    EventsParticipated = tv.EventsCount,
                    TotalHours = volHours
                });
            }

            // --- Category Distribution (already efficient — unchanged) ---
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

            // --- Event Status Distribution (reuse data from summary) ---
            report.EventStatusDistribution = eventStatusCounts
                .Select(kvp => new EventStatusDistributionDto
                {
                    Status = kvp.Key,
                    Count = kvp.Value
                })
                .ToList();

            // --- Monthly Activity (already efficient — unchanged) ---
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
                monthlyActivity.NewOrganizations.Add(orgsByYearMonth.GetValueOrDefault(key, 0));
                monthlyActivity.NewVolunteers.Add(volsByYearMonth.GetValueOrDefault(key, 0));
                monthlyActivity.NewEvents.Add(eventsByYearMonth.GetValueOrDefault(key, 0));
            }

            report.MonthlyActivity = monthlyActivity;

            // --- Recent Events (already efficient — unchanged) ---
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