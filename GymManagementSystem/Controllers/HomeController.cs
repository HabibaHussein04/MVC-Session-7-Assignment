using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Models;
using GymManagementSystem.Services.Interfaces;

namespace GymManagementSystem.Controllers;

[Authorize]
public class HomeController(IAnalyticsService analyticsService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await analyticsService.GetAnalyticsDataAsync(ct));

    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
