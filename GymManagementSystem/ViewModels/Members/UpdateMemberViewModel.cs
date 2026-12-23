using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymManagementSystem.ViewModels.Members;

public class UpdateMemberViewModel : MemberContactViewModel
{
    [BindNever]
    public int Id { get; set; }

    [BindNever]
    public string? Name { get; set; }
}
