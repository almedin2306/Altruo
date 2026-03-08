using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Data.Models;

namespace RS1_2024_25.Tests.Helpers;

/// <summary>
/// Shared helper to create an InMemory ApplicationDbContext with seed data.
/// Each test gets its own unique database name to avoid state leakage.
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Creates a fresh InMemory ApplicationDbContext.
    /// </summary>
    public static ApplicationDbContext Create(string? dbName = null)
    {
        dbName ??= Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    /// <summary>
    /// Creates a context and seeds it with common test data.
    /// Returns the context so tests can use it.
    /// </summary>
    public static ApplicationDbContext CreateWithSeedData()
    {
        var context = Create();

        // --- Roles ---
        context.Roles.AddRange(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Organizer" },
            new Role { Id = 3, Name = "Volunteer" }
        );
        context.SaveChanges();

        // --- Categories ---
        context.Categories.AddRange(
            new Category { ID = 1, Name = "Ecology", Description = "Environmental events" },
            new Category { ID = 2, Name = "Education", Description = "Learning events" }
        );
        context.SaveChanges();

        // --- Organizers (RoleId = 2) ---
        context.AppUsers.AddRange(
            new Organizer
            {
                Id = 10,
                Email = "org1@test.com",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                PhoneNumber = "+38761111111",
                DateOfRegistration = new DateTime(2025, 3, 1),
                City = "Sarajevo",
                Country = "BA",
                RoleId = 2,
                OrganizerName = "Green Org",
                Status = "approved"
            },
            new Organizer
            {
                Id = 11,
                Email = "org2@test.com",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                PhoneNumber = "+38762222222",
                DateOfRegistration = new DateTime(2025, 5, 1),
                City = "Mostar",
                Country = "BA",
                RoleId = 2,
                OrganizerName = "Edu Org",
                Status = "pending"
            }
        );
        context.SaveChanges();

        // --- Volunteers (RoleId = 3) ---
        context.AppUsers.AddRange(
            new Volunteer
            {
                Id = 20,
                Email = "vol1@test.com",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                PhoneNumber = "+38763333333",
                DateOfRegistration = new DateTime(2025, 4, 1),
                City = "Tuzla",
                Country = "BA",
                RoleId = 3,
                FirstName = "Amir",
                LastName = "Begovic",
                DateOfBirth = new DateTime(2000, 1, 15),
                Gender = "Male"
            },
            new Volunteer
            {
                Id = 21,
                Email = "vol2@test.com",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                PhoneNumber = "+38764444444",
                DateOfRegistration = new DateTime(2025, 6, 1),
                City = "Zenica",
                Country = "BA",
                RoleId = 3,
                FirstName = "Selma",
                LastName = "Hadzic",
                DateOfBirth = new DateTime(1999, 7, 20),
                Gender = "Female"
            }
        );
        context.SaveChanges();

        // --- Events ---
        context.Events.AddRange(
            new Event
            {
                ID = 100,
                Name = "Park Cleanup",
                Description = "Cleaning the city park",
                Location = "City Park",
                StartDate = new DateTime(2025, 6, 1, 9, 0, 0),
                EndDate = new DateTime(2025, 6, 1, 14, 0, 0),
                OrganizerId = 10,
                CreatedAt = DateTime.UtcNow,
                Status = "active",
                CategoryId = 1
            },
            new Event
            {
                ID = 101,
                Name = "Tutoring Day",
                Description = "Math tutoring for kids",
                Location = "Library",
                StartDate = new DateTime(2025, 7, 10, 10, 0, 0),
                EndDate = new DateTime(2025, 7, 10, 16, 0, 0),
                OrganizerId = 10,
                CreatedAt = DateTime.UtcNow,
                Status = "completed",
                CategoryId = 2
            }
        );
        context.SaveChanges();

        // --- Tasks ---
        context.MyTasks.AddRange(
            new MyTask { ID = 200, EventId = 100, Name = "Pick up trash", Description = "Zone A", RequiredVolunteers = 3 },
            new MyTask { ID = 201, EventId = 100, Name = "Plant trees", Description = "Zone B", RequiredVolunteers = 2 }
        );
        context.SaveChanges();

        // --- UserEvents (volunteer sign-ups) ---
        context.UserEvents.AddRange(
            new UserEvent { ID = 300, UserId = 20, EventId = 100, Status = "signed_up", IsPresent = true },
            new UserEvent { ID = 301, UserId = 21, EventId = 100, Status = "signed_up", IsPresent = false }
        );
        context.SaveChanges();

        // --- Task Assignments ---
        context.EventTaskAssignments.Add(new EventTaskAssignment
        {
            ID = 400,
            TaskId = 200,
            VolunteerId = 20,
            AssignedAt = DateTime.UtcNow,
            Status = "assigned"
        });
        context.SaveChanges();

        return context;
    }
}