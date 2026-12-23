using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly IMembershipRepository _membershipRepository;

    public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
    {
        _planRepository = planRepository;
        _membershipRepository = membershipRepository;
    }

    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
    {
        var plans = await _planRepository.GetAllAsync(ct);
        return plans.Select(p => new PlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        }).OrderBy(p => p.DurationDays).ToList();
    }

    public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = default)
    {
        var plan = await GetEditablePlanAsync(planId, ct);
        if (plan is null)
            return null;

        return new UpdatePlanViewModel
        {
            Id = plan.Id,
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };
    }

    public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
    {
        var plan = await GetEditablePlanAsync(id, ct);
        if (plan is null)
            return false;

        // Only update the fields exposed by the edit form.
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;
        plan.UpdatedAt = DateTime.Now;
        return await _planRepository.UpdateAsync(ct) > 0;
    }

    public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0)
            return false;
        var plan = await _planRepository.GetPlanByIdAsync(id, ct);
        if (plan is null)
            return false;

        // A plan with current or future memberships is locked.
        if (await HasMembershipsAsync(id, ct))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;
        return await _planRepository.UpdateAsync(ct) > 0;
    }

    private async Task<Plan?> GetEditablePlanAsync(int id, CancellationToken ct)
    {
        if (id <= 0)
            return null;
        var plan = await _planRepository.GetPlanByIdAsync(id, ct);
        if (plan is null || !plan.IsActive || await HasMembershipsAsync(id, ct))
            return null;

        return plan;
    }

    private Task<bool> HasMembershipsAsync(int planId, CancellationToken ct)
    {
        var now = DateTime.Now;
        return _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > now, ct);
    }
}
