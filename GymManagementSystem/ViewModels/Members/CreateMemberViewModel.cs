using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.Members;

public class CreateMemberViewModel : MemberContactViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required")]
    [BindRequired]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateOnly DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is required")]
    [BindRequired]
    [EnumDataType(typeof(Gender), ErrorMessage = "Gender is required")]
    public Gender Gender { get; set; }
    [Required(ErrorMessage = "Choose a profile photo.")]
    [Display(Name = "Profile photo")]
    public IFormFile? PhotoFile { get; set; }
}
