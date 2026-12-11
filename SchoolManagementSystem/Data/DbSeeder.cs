using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (!await db.Users.AnyAsync())
        {
            var admin = new AppUser
            {
                FullName = "System Administrator",
                Email = "admin@school.com",
                Role = "Admin"
            };

            admin.PasswordHash = new PasswordHasher<AppUser>()
                .HashPassword(admin, "@dmin2026");

            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }

        if (!await db.SchoolSettings.AnyAsync())
        {
            db.SchoolSettings.Add(new SchoolSettings());
            await db.SaveChangesAsync();
        }
    }
}
