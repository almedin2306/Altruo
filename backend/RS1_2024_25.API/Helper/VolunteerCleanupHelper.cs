using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;

namespace RS1_2024_25.API.Helper
{
    /// <summary>
    /// Shared helper that performs full cleanup of all child records
    /// before a Volunteer can be safely deleted.
    /// Used by VolunteerController.DeleteProfile (self-delete)
    /// and VolunteerController.AdminDeleteVolunteer (admin-delete).
    /// </summary>
    public static class VolunteerCleanupHelper
    {
        /// <summary>
        /// Deletes all dependent records for the given volunteer in the correct FK order,
        /// then removes the volunteer entity itself. Caller must call SaveChangesAsync after.
        /// </summary>
        public static async Task CleanupAndRemoveVolunteer(ApplicationDbContext db, int volunteerId, CancellationToken ct = default)
        {
            // 1. EventTaskAssignments (FK to MyTasks + Volunteer)
            var taskAssignments = await db.EventTaskAssignments
                .Where(e => e.VolunteerId == volunteerId)
                .ToListAsync(ct);
            db.EventTaskAssignments.RemoveRange(taskAssignments);

            // 2. UserEvents (FK to Events + AppUser)
            var userEvents = await db.UserEvents
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.UserEvents.RemoveRange(userEvents);

            // 3. UserRatings (FK to Events + Volunteer)
            var userRatings = await db.UserRatings
                .Where(e => e.VolunteerId == volunteerId)
                .ToListAsync(ct);
            db.UserRatings.RemoveRange(userRatings);

            // 4. Recommendations (FK to Volunteer)
            var recommendations = await db.Recommendations
                .Where(e => e.VolunteerId == volunteerId)
                .ToListAsync(ct);
            db.Recommendations.RemoveRange(recommendations);

            // 5. Feedbacks (FK to AppUser)
            var feedbacks = await db.Feedbacks
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.Feedbacks.RemoveRange(feedbacks);

            // 6. Notifications (FK to AppUser)
            var notifications = await db.Notifications
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.Notifications.RemoveRange(notifications);

            // 7. Achievements (FK to AppUser)
            var achievements = await db.Achievements
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.Achievements.RemoveRange(achievements);

            // 8. VolunteerInterests (FK to AppUser + Category)
            var interests = await db.VolunteerInterests
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.VolunteerInterests.RemoveRange(interests);

            // 9. RefreshTokens (FK to AppUser)
            var refreshTokens = await db.RefreshTokens
                .Where(e => e.UserId == volunteerId)
                .ToListAsync(ct);
            db.RefreshTokens.RemoveRange(refreshTokens);

            // 10. Finally, remove the Volunteer (AppUser) entity
            var volunteer = await db.AppUsers
                .FirstOrDefaultAsync(u => u.Id == volunteerId, ct);
            if (volunteer != null)
            {
                db.AppUsers.Remove(volunteer);
            }
        }
    }
}