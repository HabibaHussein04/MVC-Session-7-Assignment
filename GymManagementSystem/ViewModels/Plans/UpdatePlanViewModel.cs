using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymManagementSystem.ViewModels.Plans;

public class UpdatePlanViewModel
{
    [BindNever]
    public int Id { get; set; }

    [BindNever]
    public string? PlanName { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Duration (days)")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ErrorMessage = "Price must be positive and fit the database precision.")]
    public decimal Price { get; set; }
}
