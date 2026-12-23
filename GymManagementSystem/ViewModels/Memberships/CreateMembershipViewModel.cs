using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Memberships;

public class CreateMembershipViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a plan.")]
    [Display(Name = "Plan")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Choose a start date.")]
    [BindRequired]
    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateTime? StartDate { get; set; } = DateTime.Today;
}
