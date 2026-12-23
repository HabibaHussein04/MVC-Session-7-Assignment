using Microsoft.AspNetCore.Authorization;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers;

[Authorize]
public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;
    public MembershipController(IMembershipService membershipService) => _membershipService = membershipService;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await _membershipService.GetAllMembershipsAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
    {
        await PopulateDropDownsAsync(ct);
        return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
    {
        if (model.StartDate.HasValue && model.StartDate.Value.Date < DateTime.Today)
            ModelState.AddModelError(nameof(model.StartDate), "Start date must be today or later.");

        if (ModelState.IsValid)
        {
            if (await _membershipService.CreateMembershipAsync(model, ct))
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Could not create membership. Choose an existing member, an active plan and a valid date.");
        }
        await PopulateDropDownsAsync(ct);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int memberId, int? membershipId, CancellationToken ct)
    {
        if (await _membershipService.CancelMembershipAsync(memberId, membershipId, ct))
            TempData["SuccessMessage"] = "Membership cancelled successfully.";
        else
            TempData["ErrorMessage"] = "Cannot cancel this membership.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropDownsAsync(CancellationToken ct)
    {
        ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
    }
}
