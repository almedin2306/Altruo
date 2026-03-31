using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.DTOs;
using RS1_2024_25.API.DTOs.Events;
using RS1_2024_25.API.Helper;
using System.Security.Claims;
using RS1_2024_25.API.Validators;

namespace RS1_2024_25.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EventsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EventsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ======================== HELPER ========================
        private int GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            return claim != null ? int.Parse(claim.Value) : 0;
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        // ======================== EVENTS CRUD ========================

        /// <summary>
        /// GET /api/events/my-events?filter=all|active|past|upcoming
        /// Returns events belonging to the logged-in organizer
        /// </summary>
        [HttpGet("my-events")]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<List<EventListDto>>> GetMyEvents(
            [FromQuery] string filter = DomainConstants.EventFilter.All,
            CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var now = DateTime.UtcNow;

            var query = _db.Events
                .Include(e => e.EventCategory)
                .Include(e => e.Organizer)
                .Where(e => e.OrganizerId == userId)
                .AsQueryable();

            query = filter switch
            {
                DomainConstants.EventFilter.Active => query.Where(e => e.StartDate <= now && e.EndDate >= now && e.Status != DomainConstants.EventStatus.Cancelled),
                DomainConstants.EventFilter.Past => query.Where(e => e.EndDate < now || e.Status == DomainConstants.EventStatus.Completed),
                DomainConstants.EventFilter.Upcoming => query.Where(e => e.StartDate > now && e.Status != DomainConstants.EventStatus.Cancelled),
                _ => query
            };

            // Step 1: Materialize filtered events
            var events = await query
                .OrderByDescending(e => e.StartDate)
                .ToListAsync(ct);

            var eventIds = events.Select(e => e.ID).ToList();

            // Step 2: Batch count queries (2 SQL queries instead of 2×N correlated subqueries)
            var volunteerCounts = await _db.UserEvents
                .Where(ue => eventIds.Contains(ue.EventId)
                          && ue.Status != DomainConstants.UserEventStatus.Cancelled)
                .GroupBy(ue => ue.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count, ct);

            var taskCounts = await _db.MyTasks
                .Where(t => eventIds.Contains(t.EventId))
                .GroupBy(t => t.EventId)
                .Select(g => new { EventId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.EventId, x => x.Count, ct);

            // Step 3: In-memory projection with dictionary lookup
            var result = events.Select(e => new EventListDto
            {
                Id = e.ID,
                Name = e.Name,
                Description = e.Description,
                Location = e.Location,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                Status = e.Status,
                CategoryId = e.CategoryId,
                CategoryName = e.EventCategory != null ? e.EventCategory.Name : "",
                OrganizerName = e.Organizer != null ? e.Organizer.OrganizerName : "",
                OrganizerId = e.OrganizerId,
                VolunteerCount = volunteerCounts.GetValueOrDefault(e.ID),
                TaskCount = taskCounts.GetValueOrDefault(e.ID),
                Image = e.Image != null ? Convert.ToBase64String(e.Image) : null
            }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// GET /api/events/{id}
        /// Returns full event details with tasks and volunteers
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventDetail(int id, CancellationToken ct = default)
        {
            var ev = await _db.Events
                .Include(e => e.EventCategory)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.ID == id, ct);

            if (ev == null) return NotFound("Event not found.");

            var currentUserId = GetCurrentUserId();
            var currentRole = GetCurrentUserRole();
            var isOwner = ev.OrganizerId == currentUserId;
            var isAdmin = currentRole == "Admin";

            // ── PUBLIC VIEW: non-owners and non-admins ──
            if (!isOwner && !isAdmin)
            {
                // ──────────────────────────────────────────────────────────
                // FIX #4: Public view — batch assignment counts + status
                // BEFORE: correlated Count() subquery per task + separate
                //         completedTaskIds query = N+1 subqueries
                // AFTER:  2 batch queries + in-memory assembly
                // ──────────────────────────────────────────────────────────

                // Materialize tasks
                var publicTaskEntities = await _db.MyTasks
                    .Where(t => t.EventId == id)
                    .ToListAsync(ct);

                var publicTaskIds = publicTaskEntities.Select(t => t.ID).ToList();

                // Single batch: all assignments for this event's tasks, grouped by TaskId
                var assignmentData = await _db.EventTaskAssignments
                    .Where(a => publicTaskIds.Contains(a.TaskId))
                    .GroupBy(a => a.TaskId)
                    .Select(g => new
                    {
                        TaskId = g.Key,
                        Count = g.Count(),
                        HasCompleted = g.Any(a => a.Status == DomainConstants.TaskAssignmentStatus.Completed)
                    })
                    .ToDictionaryAsync(x => x.TaskId, ct);

                // In-memory assembly — zero additional queries
                var publicTasks = publicTaskEntities.Select(t =>
                {
                    assignmentData.TryGetValue(t.ID, out var data);
                    var count = data?.Count ?? 0;

                    string status;
                    if (count == 0)
                        status = DomainConstants.TaskAssignmentStatus.NotAssigned;
                    else if (data!.HasCompleted)
                        status = DomainConstants.TaskAssignmentStatus.Completed;
                    else
                        status = DomainConstants.TaskAssignmentStatus.InProgress;

                    return new PublicTaskDto
                    {
                        Id = t.ID,
                        Name = t.Name,
                        Description = t.Description,
                        RequiredVolunteers = t.RequiredVolunteers,
                        AssignedVolunteersCount = count,
                        Status = status
                    };
                }).ToList();

                var volunteerCount = await _db.UserEvents
                    .CountAsync(ue => ue.EventId == id && ue.Status != DomainConstants.UserEventStatus.Cancelled, ct);

                var publicDetail = new EventPublicDetailDto
                {
                    Id = ev.ID,
                    Name = ev.Name,
                    Description = ev.Description,
                    Location = ev.Location,
                    StartDate = ev.StartDate,
                    EndDate = ev.EndDate,
                    Status = ev.Status,
                    CategoryId = ev.CategoryId,
                    CategoryName = ev.EventCategory?.Name ?? "",
                    OrganizerName = ev.Organizer?.OrganizerName ?? "",
                    OrganizerId = ev.OrganizerId,
                    Image = ev.Image != null ? Convert.ToBase64String(ev.Image) : null,
                    TotalVolunteers = volunteerCount,
                    TotalTasks = publicTasks.Count,
                    Tasks = publicTasks
                };

                return Ok(publicDetail);
            }

            // ── FULL VIEW: owner organizer or admin ──

            // BATCH A: All tasks for this event (1 query)
            var taskEntities = await _db.MyTasks
                .Where(t => t.EventId == id)
                .ToListAsync(ct);

            var taskIds = taskEntities.Select(t => t.ID).ToList();

            // BATCH B: All assignments for all tasks in this event (1 query)
            var allAssignments = await _db.EventTaskAssignments
                .Where(a => taskIds.Contains(a.TaskId))
                .ToListAsync(ct);

            // BATCH C: All volunteer details for assigned volunteers (1 query)
            var assignedVolunteerIds = allAssignments.Select(a => a.VolunteerId).Distinct().ToList();

            var volunteerLookup = await _db.AppUsers.OfType<Volunteer>()
                .Where(v => assignedVolunteerIds.Contains(v.Id))
                .Select(v => new
                {
                    v.Id,
                    FullName = v.FirstName + " " + v.LastName,
                    v.Email,
                    v.Gender
                })
                .ToDictionaryAsync(v => v.Id, ct);

            // Group assignments by TaskId for O(1) lookup
            var assignmentsByTask = allAssignments
                .GroupBy(a => a.TaskId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(a =>
                    {
                        volunteerLookup.TryGetValue(a.VolunteerId, out var vol);
                        return new TaskVolunteerDto
                        {
                            AssignmentId = a.ID,
                            VolunteerId = a.VolunteerId,
                            Name = vol?.FullName ?? "Unknown",
                            Email = vol?.Email ?? "",
                            Gender = vol?.Gender,
                            AssignedAt = a.AssignedAt,
                            Status = a.Status
                        };
                    }).ToList()
                );

            // In-memory assembly — zero additional queries
            var tasks = taskEntities.Select(t =>
            {
                assignmentsByTask.TryGetValue(t.ID, out var assignedVols);
                assignedVols ??= new List<TaskVolunteerDto>();

                return new TaskDto
                {
                    Id = t.ID,
                    Name = t.Name,
                    Description = t.Description,
                    RequiredVolunteers = t.RequiredVolunteers,
                    EventId = t.EventId,
                    EventName = ev.Name,
                    AssignedVolunteersCount = assignedVols.Count,
                    AssignedVolunteers = assignedVols
                };
            }).ToList();

            // Derive task status in memory
            foreach (var t in tasks)
            {
                if (t.AssignedVolunteersCount == 0)
                    t.Status = DomainConstants.TaskAssignmentStatus.NotAssigned;
                else if (t.AssignedVolunteers.Any(a => a.Status == DomainConstants.TaskAssignmentStatus.Completed))
                    t.Status = DomainConstants.TaskAssignmentStatus.Completed;
                else
                    t.Status = DomainConstants.TaskAssignmentStatus.InProgress;
            }

            // ──────────────────────────────────────────────────────────────
            // FIX #5: Full view volunteer details
            // BEFORE: 5 separate queries per volunteer inside foreach loop
            //         (participations, event IDs, events for hours,
            //          task assignment, interests) = 5N queries
            // AFTER:  4 batch queries + in-memory assembly = 4 queries total
            // ──────────────────────────────────────────────────────────────

            // Get volunteers signed up for this event
            var userEvents = await _db.UserEvents
                .Where(ue => ue.EventId == id && ue.Status != DomainConstants.UserEventStatus.Cancelled)
                .ToListAsync(ct);

            var volunteerIds = userEvents.Select(ue => ue.UserId).ToList();

            var volunteers = await _db.AppUsers.OfType<Volunteer>()
                .Where(v => volunteerIds.Contains(v.Id))
                .ToListAsync(ct);

            // BATCH 1: Total participations for all volunteers (1 query)
            var participationCounts = await _db.UserEvents
                .Where(u => volunteerIds.Contains(u.UserId) && u.Status != DomainConstants.UserEventStatus.Cancelled)
                .GroupBy(u => u.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count, ct);

            // BATCH 2: Total hours for all volunteers (1 query)
            // Fetch event dates for all events these volunteers participated in
            var volunteerEventData = await _db.UserEvents
                .Where(u => volunteerIds.Contains(u.UserId) && u.Status != DomainConstants.UserEventStatus.Cancelled)
                .Join(_db.Events,
                    ue => ue.EventId,
                    e => e.ID,
                    (ue, e) => new { ue.UserId, e.StartDate, e.EndDate })
                .ToListAsync(ct);

            var hoursDict = volunteerEventData
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(e => MyExtensionMethods.CalculateEventHours(e.StartDate, e.EndDate))
                );

            // BATCH 3: Task assignments for this event for all volunteers (1 query)
            var assignmentsForEvent = await _db.EventTaskAssignments
                .Include(a => a.Task)
                .Where(a => a.Task!.EventId == id && volunteerIds.Contains(a.VolunteerId))
                .ToListAsync(ct);

            var assignmentDict = assignmentsForEvent
                .ToDictionary(a => a.VolunteerId);

            // BATCH 4: Interests for all volunteers (1 query)
            var allInterests = await _db.VolunteerInterests
                .Where(vi => volunteerIds.Contains(vi.UserId))
                .Include(vi => vi.EventCategory)
                .Select(vi => new { vi.UserId, CategoryName = vi.EventCategory!.Name })
                .ToListAsync(ct);

            var interestsDict = allInterests
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.CategoryName).ToList()
                );

            // Pure in-memory assembly — zero additional queries
            var volunteerDtos = new List<EventVolunteerDto>();
            foreach (var vol in volunteers)
            {
                var ue = userEvents.First(u => u.UserId == vol.Id);

                participationCounts.TryGetValue(vol.Id, out int totalParticipations);
                hoursDict.TryGetValue(vol.Id, out int totalHours);
                assignmentDict.TryGetValue(vol.Id, out var assignment);
                interestsDict.TryGetValue(vol.Id, out var interests);

                volunteerDtos.Add(new EventVolunteerDto
                {
                    Id = ue.ID,
                    UserId = vol.Id,
                    FirstName = vol.FirstName,
                    LastName = vol.LastName,
                    Email = vol.Email,
                    Gender = vol.Gender,
                    Status = ue.Status,
                    IsPresent = ue.IsPresent,
                    TotalHours = totalHours,
                    TotalParticipations = totalParticipations,
                    Interests = interests ?? new List<string>(),
                    AssignedTaskName = assignment?.Task?.Name,
                    AssignmentId = assignment?.ID
                });
            }

            var detail = new EventDetailDto
            {
                Id = ev.ID,
                Name = ev.Name,
                Description = ev.Description,
                Location = ev.Location,
                Latitude = ev.Latitude,       // ── NEW ──
                Longitude = ev.Longitude,     // ── NEW ──
                StartDate = ev.StartDate,
                EndDate = ev.EndDate,
                Status = ev.Status,
                CategoryId = ev.CategoryId,
                CategoryName = ev.EventCategory?.Name ?? "",
                OrganizerName = ev.Organizer?.OrganizerName ?? "",
                OrganizerId = ev.OrganizerId,
                Image = ev.Image != null ? Convert.ToBase64String(ev.Image) : null,
                TotalVolunteers = volunteerDtos.Count,
                PresentVolunteers = volunteerDtos.Count(v => v.IsPresent),
                TotalTasks = tasks.Count,
                PendingTasks = tasks.Count(t => t.Status == DomainConstants.TaskAssignmentStatus.NotAssigned),
                InProgressTasks = tasks.Count(t => t.Status == DomainConstants.TaskAssignmentStatus.InProgress),
                CompletedTasks = tasks.Count(t => t.Status == DomainConstants.TaskAssignmentStatus.Completed),
                Tasks = tasks,
                Volunteers = volunteerDtos
            };

            return Ok(detail);
        }

        /// <summary>
        /// POST /api/events
        /// Create a new event
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<EventListDto>> CreateEvent([FromBody] CreateEventDto dto, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();

            var (imageBytes, imageError) = ImageValidator.ValidateAndDecode(dto.Image);
            if (imageError != null)
                return BadRequest(imageError);

            var newEvent = new Event
            {
                Name = dto.Name,
                Description = dto.Description,
                Location = dto.Location,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                OrganizerId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = DomainConstants.EventStatus.Active,
                CategoryId = dto.CategoryId,
                Image = imageBytes
            };

            // ── Auto-create EventLocation if coordinates are provided ──
            // Both entities are added before SaveChangesAsync so they are
            // persisted in a single atomic database transaction.
            // EF Core resolves the FK (EventLocation.EventId) automatically
            // via the navigation property — no manual ID assignment needed.
            if (dto.Latitude.HasValue && dto.Longitude.HasValue)
            {
                newEvent.EventLocations = new List<EventLocation>
                {
                    new EventLocation
                    {
                        Name = dto.Name,
                        Address = dto.Location,
                        Latitude = dto.Latitude.Value,
                        Longitude = dto.Longitude.Value,
                        Description = null
                    }
                };
            }

            _db.Events.Add(newEvent);
            await _db.SaveChangesAsync(ct);

            // Return the created event
            var organizer = await _db.AppUsers.OfType<Organizer>().FirstOrDefaultAsync(o => o.Id == userId, ct);
            var category = await _db.Categories.FindAsync(dto.CategoryId);

            return Ok(new EventListDto
            {
                Id = newEvent.ID,
                Name = newEvent.Name,
                Description = newEvent.Description,
                Location = newEvent.Location,
                StartDate = newEvent.StartDate,
                EndDate = newEvent.EndDate,
                Status = newEvent.Status,
                CategoryId = newEvent.CategoryId,
                CategoryName = category?.Name ?? "",
                OrganizerName = organizer?.OrganizerName ?? "",
                OrganizerId = userId,
                VolunteerCount = 0,
                TaskCount = 0,
                Image = newEvent.Image != null ? Convert.ToBase64String(newEvent.Image) : null
            });
        }

        /// <summary>
        /// PUT /api/events/{id}
        /// Update an event
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] UpdateEventDto dto, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == id && e.OrganizerId == userId, ct);
            if (ev == null) return NotFound("Event not found or you are not the owner.");

            ev.Name = dto.Name;
            ev.Description = dto.Description;
            ev.Location = dto.Location;
            ev.Latitude = dto.Latitude;
            ev.Longitude = dto.Longitude;
            ev.StartDate = dto.StartDate;
            ev.EndDate = dto.EndDate;
            ev.CategoryId = dto.CategoryId;

            if (!string.IsNullOrEmpty(dto.Status))
                ev.Status = dto.Status;

            if (!string.IsNullOrEmpty(dto.Image))
            {
                var (imgBytes, imgError) = ImageValidator.ValidateAndDecode(dto.Image);
                if (imgError != null)
                    return BadRequest(imgError);
                ev.Image = imgBytes;
            }

            // ── Sync EventLocation ──
            // Remove existing locations for this event, then re-create if coordinates exist
            var existingLocations = await _db.EventLocations.Where(el => el.EventId == id).ToListAsync(ct);
            _db.EventLocations.RemoveRange(existingLocations);

            if (dto.Latitude.HasValue && dto.Longitude.HasValue)
            {
                _db.EventLocations.Add(new EventLocation
                {
                    EventId = id,
                    Name = dto.Name,
                    Address = dto.Location,
                    Latitude = dto.Latitude.Value,
                    Longitude = dto.Longitude.Value,
                    Description = null
                });
            }

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        /// <summary>
        /// DELETE /api/events/{id}
        /// Delete an event and related data
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteEvent(int id, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == id && e.OrganizerId == userId, ct);
            if (ev == null) return NotFound("Event not found or you are not the owner.");

            // Delete related task assignments first
            var taskIds = await _db.MyTasks.Where(t => t.EventId == id).Select(t => t.ID).ToListAsync(ct);
            var assignments = await _db.EventTaskAssignments.Where(a => taskIds.Contains(a.TaskId)).ToListAsync(ct);
            _db.EventTaskAssignments.RemoveRange(assignments);

            // Delete tasks
            var tasks2 = await _db.MyTasks.Where(t => t.EventId == id).ToListAsync(ct);
            _db.MyTasks.RemoveRange(tasks2);

            // Delete user events
            var userEvents2 = await _db.UserEvents.Where(ue => ue.EventId == id).ToListAsync(ct);
            _db.UserEvents.RemoveRange(userEvents2);

            // Delete event locations
            var locations = await _db.EventLocations.Where(el => el.EventId == id).ToListAsync(ct);
            _db.EventLocations.RemoveRange(locations);

            // Delete feedbacks for this event
            var feedbacks = await _db.Feedbacks.Where(f => f.EventId == id).ToListAsync(ct);
            _db.Feedbacks.RemoveRange(feedbacks);

            // Delete notifications for this event
            var notifications = await _db.Notifications.Where(n => n.EventId == id).ToListAsync(ct);
            _db.Notifications.RemoveRange(notifications);

            // Delete user ratings for this event
            var ratings = await _db.UserRatings.Where(ur => ur.EventId == id).ToListAsync(ct);
            _db.UserRatings.RemoveRange(ratings);



            _db.Events.Remove(ev);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // ======================== TASKS CRUD ========================

        /// <summary>
        /// POST /api/events/{eventId}/tasks
        /// </summary>
        [HttpPost("{eventId}/tasks")]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult<TaskDto>> CreateTask(int eventId, [FromBody] CreateTaskDto dto, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == eventId && e.OrganizerId == userId, ct);
            if (ev == null) return NotFound("Event not found or you are not the owner.");

            var task = new MyTask
            {
                EventId = eventId,
                Name = dto.Name,
                Description = dto.Description,
                RequiredVolunteers = dto.RequiredVolunteers
            };

            _db.MyTasks.Add(task);
            await _db.SaveChangesAsync(ct);

            return Ok(new TaskDto
            {
                Id = task.ID,
                Name = task.Name,
                Description = task.Description,
                RequiredVolunteers = task.RequiredVolunteers,
                AssignedVolunteersCount = 0,
                Status = DomainConstants.TaskAssignmentStatus.NotAssigned,
                EventId = eventId,
                EventName = ev.Name,
                AssignedVolunteers = new()
            });
        }

        /// <summary>
        /// PUT /api/events/tasks/{taskId}
        /// </summary>
        [HttpPut("tasks/{taskId}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> UpdateTask(int taskId, [FromBody] UpdateTaskDto dto, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var task = await _db.MyTasks.Include(t => t.Event).FirstOrDefaultAsync(t => t.ID == taskId, ct);
            if (task == null) return NotFound("Task not found.");
            if (task.Event?.OrganizerId != userId) return Forbid();

            task.Name = dto.Name;
            task.Description = dto.Description;
            task.RequiredVolunteers = dto.RequiredVolunteers;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        /// <summary>
        /// DELETE /api/events/tasks/{taskId}
        /// </summary>
        [HttpDelete("tasks/{taskId}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteTask(int taskId, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var task = await _db.MyTasks.Include(t => t.Event).FirstOrDefaultAsync(t => t.ID == taskId, ct);
            if (task == null) return NotFound("Task not found.");
            if (task.Event?.OrganizerId != userId) return Forbid();

            // Remove assignments first
            var assignments = await _db.EventTaskAssignments.Where(a => a.TaskId == taskId).ToListAsync(ct);
            _db.EventTaskAssignments.RemoveRange(assignments);

            _db.MyTasks.Remove(task);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // ======================== VOLUNTEER MANAGEMENT ========================

        /// <summary>
        /// PUT /api/events/{eventId}/volunteers/{userId}/attendance
        /// Toggle volunteer attendance
        /// </summary>
        [HttpPut("{eventId}/volunteers/{userId}/attendance")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> ToggleAttendance(int eventId, int userId,
            [FromBody] ToggleAttendanceDto dto, CancellationToken ct = default)
        {
            var currentUserId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == eventId, ct);
            if (ev == null) return NotFound("Event not found.");
            if (ev.OrganizerId != currentUserId) return Forbid();

            var ue = await _db.UserEvents
                .FirstOrDefaultAsync(u => u.EventId == eventId && u.UserId == userId, ct);
            if (ue == null) return NotFound("Volunteer not signed up for this event.");

            ue.IsPresent = dto.IsPresent;
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        /// <summary>
        /// DELETE /api/events/{eventId}/volunteers/{userId}
        /// Remove volunteer from event
        /// </summary>
        [HttpDelete("{eventId}/volunteers/{userId}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> RemoveVolunteer(int eventId, int userId, CancellationToken ct = default)
        {
            var organizerId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == eventId && e.OrganizerId == organizerId, ct);
            if (ev == null) return NotFound("Event not found or not your event.");

            var ue = await _db.UserEvents
                .FirstOrDefaultAsync(u => u.EventId == eventId && u.UserId == userId, ct);
            if (ue == null) return NotFound("Volunteer not found.");

            // Also remove any task assignments
            var taskIds = await _db.MyTasks.Where(t => t.EventId == eventId).Select(t => t.ID).ToListAsync(ct);
            var assignmentsToRemove = await _db.EventTaskAssignments
                .Where(a => a.VolunteerId == userId && taskIds.Contains(a.TaskId))
                .ToListAsync(ct);
            _db.EventTaskAssignments.RemoveRange(assignmentsToRemove);

            _db.UserEvents.Remove(ue);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // ======================== TASK ASSIGNMENTS ========================

        /// <summary>
        /// POST /api/events/tasks/assign
        /// Assign a volunteer to a task
        /// </summary>
        [HttpPost("tasks/assign")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> AssignVolunteerToTask([FromBody] AssignVolunteerDto dto, CancellationToken ct = default)
        {
            // Check task exists
            var task = await _db.MyTasks.Include(t => t.Event).FirstOrDefaultAsync(t => t.ID == dto.TaskId, ct);
            if (task == null) return NotFound("Task not found.");

            var currentUserId = GetCurrentUserId();
            if (task.Event == null || task.Event.OrganizerId != currentUserId) return Forbid();

            // 2. Verify the event belongs to the currently logged-in organizer
            if (task.Event == null || task.Event.OrganizerId != currentUserId)
                return Forbid("You are not the organizer of the event this task belongs to.");

            // 3. Verify the volunteer is signed up (not cancelled) for this event
            var isSignedUp = await _db.UserEvents
                .AnyAsync(ue => ue.EventId == task.EventId
                             && ue.UserId == dto.VolunteerId
                             && ue.Status != DomainConstants.UserEventStatus.Cancelled, ct);
            if (!isSignedUp)
                return BadRequest("Volunteer is not signed up for this event.");

            // 4. Verify the target user is actually a Volunteer
            var isVolunteer = await _db.AppUsers.OfType<Volunteer>()
                .AnyAsync(v => v.Id == dto.VolunteerId, ct);
            if (!isVolunteer)
                return BadRequest("The specified user is not a volunteer.");


            // Check not already assigned to this task
            var existing = await _db.EventTaskAssignments
                .AnyAsync(a => a.TaskId == dto.TaskId && a.VolunteerId == dto.VolunteerId, ct);
            if (existing) return BadRequest("Volunteer already assigned to this task.");

            // Check task not full
            var currentCount = await _db.EventTaskAssignments.CountAsync(a => a.TaskId == dto.TaskId, ct);
            if (currentCount >= task.RequiredVolunteers)
                return BadRequest("Task is already full.");

            var assignment = new EventTaskAssignment
            {
                TaskId = dto.TaskId,
                VolunteerId = dto.VolunteerId,
                AssignedAt = DateTime.UtcNow,
                Status = DomainConstants.TaskAssignmentStatus.Assigned
            };

            _db.EventTaskAssignments.Add(assignment);
            await _db.SaveChangesAsync(ct);

            return Ok(new { id = assignment.ID });
        }

        /// <summary>
        /// DELETE /api/events/tasks/assignments/{assignmentId}
        /// Remove a volunteer from a task
        /// </summary>
        [HttpDelete("tasks/assignments/{assignmentId}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> RemoveAssignment(int assignmentId, CancellationToken ct = default)
        {
            var assignment = await _db.EventTaskAssignments.Include(a => a.Task).ThenInclude(t => t!.Event).FirstOrDefaultAsync(a => a.ID == assignmentId, ct);
            if (assignment == null) return NotFound("Assignment not found.");

            var currentUserId = GetCurrentUserId();
            if (assignment.Task?.Event == null || assignment.Task.Event.OrganizerId != currentUserId)
                return Forbid();

            _db.EventTaskAssignments.Remove(assignment);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        /// <summary>
        /// POST /api/events/{eventId}/tasks/auto-assign
        /// Automatically assign unassigned volunteers to tasks
        /// </summary>
        [HttpPost("{eventId}/tasks/auto-assign")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> AutoAssignVolunteers(int eventId, CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.ID == eventId && e.OrganizerId == userId, ct);
            if (ev == null) return NotFound("Event not found or not your event.");

            // Get all tasks with their current assignment count
            var tasks2 = await _db.MyTasks
                .Where(t => t.EventId == eventId)
                .ToListAsync(ct);

            var taskIds = tasks2.Select(t => t.ID).ToList();

            // Single batch: assignment counts per task (1 query instead of N)
            var taskAssignmentCounts = await _db.EventTaskAssignments
                .Where(a => taskIds.Contains(a.TaskId))
                .GroupBy(a => a.TaskId)
                .Select(g => new { TaskId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TaskId, x => x.Count, ct);

            // Ensure every task has an entry (0 for unassigned tasks)
            foreach (var t in tasks2)
            {
                taskAssignmentCounts.TryAdd(t.ID, 0);
            }

            // Get all volunteer IDs signed up for this event
            var signedUpVolunteerIds = await _db.UserEvents
                .Where(ue => ue.EventId == eventId && ue.Status != DomainConstants.UserEventStatus.Cancelled)
                .Select(ue => ue.UserId)
                .ToListAsync(ct);

            // Get already assigned volunteer IDs for this event's tasks
            var alreadyAssignedIds = await _db.EventTaskAssignments
                .Where(a => taskIds.Contains(a.TaskId))
                .Select(a => a.VolunteerId)
                .Distinct()
                .ToListAsync(ct);

            // Unassigned volunteers
            var unassignedIds = signedUpVolunteerIds.Except(alreadyAssignedIds).ToList();

            var random = new Random();
            var assignmentsCreated = 0;

            foreach (var volId in unassignedIds)
            {
                // Find tasks that still have space
                var availableTasks = tasks2
                    .Where(t => taskAssignmentCounts[t.ID] < t.RequiredVolunteers)
                    .ToList();

                if (availableTasks.Count == 0) break;

                var selectedTask = availableTasks[random.Next(availableTasks.Count)];

                _db.EventTaskAssignments.Add(new EventTaskAssignment
                {
                    TaskId = selectedTask.ID,
                    VolunteerId = volId,
                    AssignedAt = DateTime.UtcNow,
                    Status = DomainConstants.TaskAssignmentStatus.Assigned
                });

                taskAssignmentCounts[selectedTask.ID]++;
                assignmentsCreated++;
            }

            await _db.SaveChangesAsync(ct);
            return Ok(new { assignmentsCreated });
        }

        // ======================== CATEGORIES ========================

        /// <summary>
        /// GET /api/events/categories
        /// Get all event categories (public endpoint, used by all roles for dropdown filters)
        /// </summary>
        [HttpGet("categories")]
        [Authorize]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories(CancellationToken ct = default)
        {
            var categories = await _db.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto { Id = c.ID, Name = c.Name })
                .ToListAsync(ct);
            return Ok(categories);
        }
    }
}