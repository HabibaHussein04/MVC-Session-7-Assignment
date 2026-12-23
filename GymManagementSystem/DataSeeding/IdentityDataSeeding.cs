using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding;

public static class IdentityDataSeeding
{
    public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager, IConfiguration configuration,
        IWebHostEnvironment environment, ILogger logger)
    {
        foreach (var name in new[] { "SuperAdmin", "Admin" })
            if (!await roleManager.RoleExistsAsync(name))
                EnsureSuccess(await roleManager.CreateAsync(new IdentityRole(name)));

        // Known training-only credentials are enabled only in Development.
        // Outside Development, supply a strong password through configuration.
        var password = configuration["IdentitySeed:Password"];
        if (string.IsNullOrWhiteSpace(password) && environment.IsDevelopment())
            password = "P@ssw0rd";
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Identity staff seeding skipped: no configured seed password.");
            return;
        }

        var accounts = new[]
        {
            (First: "Gym", Last: "Admin", Name: "GymAdmin", Email: configuration["IdentitySeed:SuperAdminEmail"] ?? "admin@gym.com", Phone: "01000000000", Role: "SuperAdmin"),
            (First: "Front", Last: "Desk", Name: "FrontDesk", Email: configuration["IdentitySeed:AdminEmail"] ?? "desk@gym.com", Phone: "01100000000", Role: "Admin"),
            (First: "Second", Last: "Admin", Name: "FrontDesk02", Email: configuration["IdentitySeed:SecondAdminEmail"] ?? "desk02@gym.com", Phone: "01200000000", Role: "Admin")
        };
        foreach (var account in accounts)
        {
            var user = await userManager.FindByNameAsync(account.Name);
            if (user is not null) continue; // Do not reset existing users' passwords.
            user = new ApplicationUser
            {
                FirstName = account.First, LastName = account.Last, UserName = account.Name,
                Email = account.Email, PhoneNumber = account.Phone, LockoutEnabled = true
            };
            EnsureSuccess(await userManager.CreateAsync(user, password));
            EnsureSuccess(await userManager.AddToRoleAsync(user, account.Role));
            logger.LogInformation("Seeded staff account {Name} with role {Role}.", account.Name, account.Role);
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Identity seeding failed: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
