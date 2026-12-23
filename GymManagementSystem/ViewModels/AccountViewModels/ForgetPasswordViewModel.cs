using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.AccountViewModels;

public class ForgetPasswordViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}
