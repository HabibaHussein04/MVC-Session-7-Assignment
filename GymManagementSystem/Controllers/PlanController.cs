using Microsoft.AspNetCore.Authorization;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var plans = await _planService.GetAllPlansAsync(ct);
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
    {
        var model = await _planService.GetPlanViewModelAsync(id, ct);
        if (model is null)
        {
            TempData["ErrorMessage"] = "This plan can't be edited.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct)
    {
        // Reload the display-only name and route ID; never trust submitted values.
        var current = await _planService.GetPlanViewModelAsync(id, ct);
        if (current is null)
        {
            TempData["ErrorMessage"] = "This plan can't be edited.";
            return RedirectToAction(nameof(Index));
        }
        model.Id = current.Id;
        model.PlanName = current.PlanName;

        if (!ModelState.IsValid)
            return View(model);

        var updated = await _planService.UpdatePlanAsync(id, model, ct);
        if (updated)
            TempData["SuccessMessage"] = "Plan updated successfully.";
        else
            TempData["ErrorMessage"] = "Plan failed to update.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
    {
        var toggled = await _planService.ToggleActivationAsync(id, ct);
        if (toggled)
            TempData["SuccessMessage"] = "Plan status updated successfully.";
        else
            TempData["ErrorMessage"] = "Plan status could not be changed. A plan with active or upcoming memberships cannot be deactivated.";
        return RedirectToAction(nameof(Index));
    }
}
