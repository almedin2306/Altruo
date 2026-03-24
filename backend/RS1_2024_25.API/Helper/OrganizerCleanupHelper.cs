using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;

namespace RS1_2024_25.API.Helper
{
    /// <summary>
    /// Shared helper that performs full recursive cleanup of all child records
    /// before an Organizer can be safely deleted.
    /// Used by AccountController (self-delete) and OrganizersController (admin-delete).
    /// </summary>
    public static class OrganizerCleanupHelper
    {
        /// <summary>
        /// Deletes all dependent records for the given organizer in the correct FK order,
        /// then removes the organizer entity itself. Caller must call SaveChangesAsync after.
        /// </summary>
        public static async Task CleanupAndRemoveOrganizer(ApplicationDbContext db, int organizerId, CancellationToken ct = default)
        {
            // 1. Get all event IDs owned by this organizer
            var eventIds = await db.Events
                .Where(e => e.OrganizerId == organizerId)
                .Select(e => e.ID)
                .ToListAsync(ct);

            if (eventIds.Count > 0)
            {
                // 2. Get all task IDs for those events
                var taskIds = await db.MyTasks
                    .Where(t => eventIds.Contains(t.EventId))
                    .Select(t => t.ID)
                    .ToListAsync(ct);

                // 3. Delete EventTaskAssignments (deepest child — FK to MyTasks)
                if (taskIds.Count > 0)
                {
                    var assignments = await db.EventTaskAssignments
                        .Where(a => taskIds.Contains(a.TaskId))
                        .ToListAsync(ct);
                    db.EventTaskAssignments.RemoveRange(assignments);
                }

                // 4. Delete MyTasks (FK to Events)
                var tasks = await db.MyTasks
                    .Where(t => eventIds.Contains(t.EventId))
                    .ToListAsync(ct);
                db.MyTasks.RemoveRange(tasks);

                // 5. Delete UserEvents (FK to Events)
                var userEvents = await db.UserEvents
                    .Where(ue => eventIds.Contains(ue.EventId))
                    .ToListAsync(ct);
                db.UserEvents.RemoveRange(userEvents);

                // 6. Delete EventLocations (FK to Events)
                var eventLocations = await db.EventLocations
                    .Where(el => eventIds.Contains(el.EventId))
                    .ToListAsync(ct);
                db.EventLocations.RemoveRange(eventLocations);

                // 7. Delete Feedbacks (FK to Events)
                var feedbacks = await db.Feedbacks
                    .Where(f => f.EventId.HasValue && eventIds.Contains(f.EventId.Value))
                    .ToListAsync(ct);
                db.Feedbacks.RemoveRange(feedbacks);

                // 8. Delete Notifications (FK to Events)
                var notifications = await db.Notifications
                    .Where(n => n.EventId.HasValue && eventIds.Contains(n.EventId.Value))
                    .ToListAsync(ct);
                db.Notifications.RemoveRange(notifications);

                // 9. Delete UserRatings (FK to Events)
                var userRatings = await db.UserRatings
                    .Where(ur => eventIds.Contains(ur.EventId))
                    .ToListAsync(ct);
                db.UserRatings.RemoveRange(userRatings);

                // 10. Delete Events
                var events = await db.Events
                    .Where(e => eventIds.Contains(e.ID))
                    .ToListAsync(ct);
                db.Events.RemoveRange(events);
            }

            // 11. Delete Recommendations (FK OrganizerId → Organizer)
            var recommendations = await db.Recommendations
                .Where(r => r.OrganizerId == organizerId)
                .ToListAsync(ct);
            db.Recommendations.RemoveRange(recommendations);

            // 12. Delete VerificationRequests (FK OrganizerId → Organizer)
            var verificationRequests = await db.VerificationRequests
                .Where(vr => vr.OrganizerId == organizerId)
                .ToListAsync(ct);
            db.VerificationRequests.RemoveRange(verificationRequests);

            // 13. Delete RefreshTokens (FK UserId → AppUser)
            var refreshTokens = await db.RefreshTokens
                .Where(rt => rt.UserId == organizerId)
                .ToListAsync(ct);
            db.RefreshTokens.RemoveRange(refreshTokens);

            // 14. Delete Feedbacks where UserId = organizer (organizer may have authored feedback)
            var organizerFeedbacks = await db.Feedbacks
                .Where(f => f.UserId == organizerId)
                .ToListAsync(ct);
            db.Feedbacks.RemoveRange(organizerFeedbacks);

            // 15. Delete Notifications where UserId = organizer
            var organizerNotifications = await db.Notifications
                .Where(n => n.UserId == organizerId)
                .ToListAsync(ct);
            db.Notifications.RemoveRange(organizerNotifications);

            // 16. Finally, remove the Organizer (AppUser) entity
            var organizer = await db.AppUsers
                .FirstOrDefaultAsync(u => u.Id == organizerId, ct);
            if (organizer != null)
            {
                db.AppUsers.Remove(organizer);
            }
        }
    }
}