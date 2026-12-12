
using ECommerce.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.API.Data;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var passwordHasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>();

        var email = configuration["Admin:Email"]
            ?? throw new InvalidOperationException("Admin email is missing.");

        var password = configuration["Admin:Password"]
            ?? throw new InvalidOperationException("Admin password is missing.");

        email = email.Trim().ToLowerInvariant();

        var existingAdmin = await context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingAdmin != null)
        {
            return;
        }

        var admin = new User
        {
            Name = "System Admin",
            Email = email,
            Role = "Admin",
            IsActive = true
        };

        admin.PasswordHash =
            passwordHasher.HashPassword(admin, password);

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}
