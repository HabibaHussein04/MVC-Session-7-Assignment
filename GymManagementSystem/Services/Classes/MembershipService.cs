using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Classes;

public class MembershipService : IMembershipService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IMapper _mapper;

    public MembershipService(IMembershipRepository membershipRepository, IMapper mapper,
        IPlanRepository planRepository, IMemberRepository memberRepository)
    {
        _membershipRepository = membershipRepository;
        _mapper = mapper;
        _planRepository = planRepository;
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
    {
        // Session 6 demo lists all memberships, including the retained expired history.
        var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
        return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
    }

    public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
    {
        var members = (await _memberRepository.GetAllAsync(ct)).OrderBy(m => m.Name);
        return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
    }

    public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
    {
        var plans = (await _planRepository.GetAllAsync(p => p.IsActive, ct)).OrderBy(p => p.Name);
        return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
    }

    public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
    {
        if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
        var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
        if (plan is null || !plan.IsActive) return false;

        var now = DateTime.Now;
        if (!model.StartDate.HasValue || model.StartDate.Value.Date < now.Date) return false;
        var startDate = model.StartDate.Value.Date == now.Date ? now : model.StartDate.Value.Date;

        // A renewal cannot overlap the current or upcoming membership.
        var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
        if (latestEndDate.HasValue && startDate < latestEndDate.Value)
            startDate = latestEndDate.Value;
        if (startDate > DateTime.MaxValue.AddDays(-plan.DurationDays)) return false;

        var membership = new Membership
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)
        };
        return await _membershipRepository.AddAsync(membership, ct) > 0;
    }

    public async Task<bool> CancelMembershipAsync(int memberId, int? membershipId = null, CancellationToken ct = default)
    {
        var now = DateTime.Now;
        var membership = await _membershipRepository.FirstOrDefaultAsync(
            m => m.MemberId == memberId && m.EndDate > now &&
                (!membershipId.HasValue || m.Id == membershipId.Value), tracking: true, ct: ct);
        if (membership is null) return false;

        // Upcoming memberships never started; active ones are retained as history.
        if (membership.StartDate > now)
            return await _membershipRepository.DeleteAsync(membership, ct) > 0;

        membership.EndDate = now;
        membership.UpdatedAt = now;
        return await _membershipRepository.UpdateAsync(ct) > 0;
    }
}
