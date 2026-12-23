using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Members;

public abstract class MemberContactViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [RegularExpression(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", ErrorMessage = "Invalid email format")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^(010|011|012|015)[0-9]{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile number")]
    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Building number is required")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
    [Display(Name = "Building No.")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "City is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers and spaces")]
    public string Street { get; set; } = string.Empty;
}
