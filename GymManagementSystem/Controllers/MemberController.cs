using Microsoft.AspNetCore.Authorization;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.Services.Classes;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

[Authorize]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;

    public MemberController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await _memberService.GetAllMembersAsync(ct));
    }

    [HttpGet]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        return member is null ? NotFound() : View(member);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.DateOfBirth == default || model.DateOfBirth > DateOnly.FromDateTime(DateTime.Now).AddYears(-16))
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "A member must be at least 16 years old.");
            return View(model);
        }

        if (!await _memberService.CreateMemberAsync(model, ct))
        {
            ModelState.AddModelError(string.Empty, "Member could not be created. Email and phone must be unique and the photo must be a valid JPG or PNG up to 5 MB.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
    {
        var model = await _memberService.GetMemberToUpdateAsync(id, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        // Reload protected values from the database, even when validation fails.
        var existing = await _memberService.GetMemberToUpdateAsync(id, ct);
        if (existing is null) return NotFound();
        model.Id = existing.Id;
        model.Name = existing.Name;

        if (!ModelState.IsValid)
            return View(model);

        if (!await _memberService.UpdateMemberDetailsAsync(id, model, ct))
        {
            ModelState.AddModelError(string.Empty, "Member could not be updated. Email and phone must be unique.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var model = await _memberService.GetMemberDetailsAsync(id, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "SuperAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        if (await _memberService.RemoveMemberAsync(id, ct))
            TempData["SuccessMessage"] = "Member deleted successfully.";
        else
            TempData["ErrorMessage"] = "Member could not be deleted. Cancel active or upcoming memberships first.";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Picture([FromRoute] int id, CancellationToken ct)
    {
        var photo = await _memberService.GetMemberPhotoAsync(id, ct);
        if (string.IsNullOrEmpty(photo)) return NotFound();
        var file = _attachmentService.GetFile(photo, MemberService.PhotosFolder);
        if (file is null) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(file.Value.Stream, file.Value.ContentType);
    }
}
