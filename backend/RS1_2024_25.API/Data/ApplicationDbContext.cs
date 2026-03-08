using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data.Models;


namespace RS1_2024_25.API.Data
{
    public class ApplicationDbContext(
        DbContextOptions options) : DbContext(options)
    {
        // ============ CORE USER TABLES ============
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<Role> Roles { get; set; }

        // ============ DOMAIN TABLES ============
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventLocation> EventLocations { get; set; }
        public DbSet<EventTaskAssignment> EventTaskAssignments { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<MyTask> MyTasks { get; set; }
        public DbSet<UserEvent> UserEvents { get; set; }
        public DbSet<UserRating> UserRatings { get; set; }
        public DbSet<VerificationRequest> VerificationRequests { get; set; }
        public DbSet<VolunteerInterest> VolunteerInterests { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // TPH (Table-Per-Hierarchy) nasljeđivanje za AppUser
            modelBuilder.Entity<AppUser>()
                .HasDiscriminator<string>("ClassType")
                .HasValue<Admin>("Admin")
                .HasValue<Organizer>("Organizer")
                .HasValue<Volunteer>("Volunteer");

            // Disable cascade delete globally
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }
    }
}