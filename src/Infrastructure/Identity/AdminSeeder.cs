using CinemaBooking.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaBooking.Infrastructure.Identity;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        string email = configuration["Admin:Email"]
            ?? throw new InvalidOperationException("Admin:Email is not configured");
        string password = configuration["Admin:Password"]
            ?? throw new InvalidOperationException("Admin:Password is not configured");

        AppUser? admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new AppUser
            {
                Email = email,
                UserName = email,
                FirstName = "Admin",
                LastName = "Admin",
                CreatedAtUtc = DateTime.UtcNow
            };
            EnsureSucceeded(await userManager.CreateAsync(admin, password));
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            EnsureSucceeded(await userManager.AddToRoleAsync(admin, "Admin"));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
