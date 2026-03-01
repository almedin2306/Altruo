using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data.Models;
using System.Security.Cryptography;
using System.Text;

namespace RS1_2024_25.API.Data
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext db)
        {
            // ============ SEED ROLE (ako ne postoje) ============
            if (!await db.Roles.AnyAsync())
            {
                db.Roles.AddRange(
                    new Role { Id = 1, Name = "Admin" },
                    new Role { Id = 2, Name = "Organizer" },
                    new Role { Id = 3, Name = "Volunteer" }
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Roles seeded: Admin, Organizer, Volunteer");
            }

            // ============ SEED ADMIN (ako ne postoji) ============
            var adminExists = await db.AppUsers.OfType<Admin>().AnyAsync();
            if (!adminExists)
            {
                using var hmac = new HMACSHA512();
                var adminPassword = "Admin123!"; // Promijeni nakon prvog logina!

                var admin = new Admin
                {
                    Email = "admin@altruo.com",
                    PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(adminPassword))),
                    PasswordSalt = Convert.ToBase64String(hmac.Key),
                    PhoneNumber = "000000000",
                    RoleId = 1, // Admin
                    DateOfRegistration = DateTime.UtcNow,
                    City = "Sarajevo",
                    Country = "BiH"
                };

                db.AppUsers.Add(admin);
                await db.SaveChangesAsync();

                Console.WriteLine("========================================");
                Console.WriteLine("  ADMIN SEED KREIRAN:");
                Console.WriteLine("  Email: admin@altruo.com");
                Console.WriteLine("  Password: Admin123!");
                Console.WriteLine("  PROMIJENI LOZINKU NAKON PRVOG LOGINA!");
                Console.WriteLine("========================================");
            }
        }
    }
}
