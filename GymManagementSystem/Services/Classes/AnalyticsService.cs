using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Classes;

public class AnalyticsService(
    IGenericRepository<Member> memberRepository,
    IGenericRepository<Trainer> trainerRepository,
    IGenericRepository<Session> sessionRepository,
    IPlanRepository planRepository) : IAnalyticsService
{
    public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
    {
        var now = DateTime.Now;
        return new AnalyticsViewModel
        {
            TotalMembers = await memberRepository.CountAsync(ct: ct),
            ActiveMembers = await memberRepository.CountAsync(m => m.Memberships.Any(s =>
                s.StartDate <= now && s.EndDate > now), ct),
            TotalTrainers = await trainerRepository.CountAsync(ct: ct),
            ActivePlans = await planRepository.CountAsync(p => p.IsActive, ct),
            UpcomingSessions = await sessionRepository.CountAsync(s => s.StartDate > now, ct),
            OngoingSessions = await sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
            CompletedSessions = await sessionRepository.CountAsync(s => s.EndDate <= now, ct)
        };
    }
}
