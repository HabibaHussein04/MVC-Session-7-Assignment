using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DataSeeding;

public static class GymDataSeeding
{
    public static async Task SeedAsync(GymDbContext dbContext, string seedFilesPath, ILogger logger,
        CancellationToken ct = default)
    {
        if (await dbContext.Plans.AnyAsync(ct)) return;

        var plans = await LoadDataFromJsonFileAsync<Plan>("plans.json", seedFilesPath, ct);
        if (plans.Count == 0) return;

        dbContext.Plans.AddRange(plans);
        await dbContext.SaveChangesAsync(ct);
        logger.LogInformation("Seeded {Count} plans.", plans.Count);
    }

    private static async Task<List<T>> LoadDataFromJsonFileAsync<T>(string fileName, string folderName,
        CancellationToken ct)
    {
        var path = Path.Combine(folderName, fileName);
        await using var file = File.OpenRead(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        return await JsonSerializer.DeserializeAsync<List<T>>(file, options, ct) ?? [];
    }
}
