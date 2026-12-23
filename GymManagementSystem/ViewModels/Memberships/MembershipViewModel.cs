namespace GymManagementSystem.ViewModels.Memberships;

public class MembershipViewModel
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RemainingDays => Math.Max(0, (EndDate - DateTime.Now).Days);
}
