using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;

namespace PRN232.LMS.Repositories.Context
{
    public static class UserSeeder
    {
        public static async Task SeedUsersAsync(LmsDbContext context)
        {
            if (await context.Users.AnyAsync())
            {
                return;
            }

            var users = new[]
            {
                new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Role = "Admin"
                },
                new User
                {
                    Username = "teacher",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Role = "Teacher"
                },
                new User
                {
                    Username = "student",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                    Role = "Student"
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }
    }
}
