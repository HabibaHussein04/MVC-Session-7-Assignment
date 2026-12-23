namespace GymManagementSystem.ViewModels.Members;

public class MemberDetailsViewModel : MemberViewModel
{
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public string? MembershipStatus { get; set; }
    public DateTime? MembershipStartDate { get; set; }
    public DateTime? MembershipEndDate { get; set; }
}
