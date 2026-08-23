using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RTH_MonitoringSystem.Application.Interfaces;
using RTH_MonitoringSystem.Domain.Entities;

namespace RTH_MonitoringSystem.Infrastructure.Persistence
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>(); 

            var adminExists = await context.Users.AnyAsync(u => u.UserName == "admin");
            if(adminExists)
            {
                return;
            }

            var manGender = await context.Genders.FirstOrDefaultAsync(g => g.Name == "Man");
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");

            var admin = new User
            {
                UserName = "admin",
                Email = "admin@diabetes-system.az",
                FullName = "System Administrator",
                PasswordHash = passwordHasher.HashPassword("Admin123!"),
                GenderId = manGender.Id,
                DateOfBirth = DateTime.SpecifyKind(new DateTime(1990, 1, 1), DateTimeKind.Utc),
                RoleId = adminRole.Id,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true,
                IsActive = true
            };

            context.Users.Add(admin);   
            await context.SaveChangesAsync();
        }
    }
}
