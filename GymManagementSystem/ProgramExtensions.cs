using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem;

public static class ProgramExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            await db.Database.MigrateAsync();
            await GymDataSeeding.SeedAsync(db,
                Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files"), logger);
            await IdentityDataSeeding.SeedIdentityAsync(
                scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(),
                scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
                app.Configuration, app.Environment, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Gym database migration or seeding failed. Check the SQL Server connection.");
            throw;
        }
    }
}
