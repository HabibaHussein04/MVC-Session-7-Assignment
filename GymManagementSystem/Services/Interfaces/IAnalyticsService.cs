using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Services.Interfaces;

public interface IAnalyticsService
{
    Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
}
