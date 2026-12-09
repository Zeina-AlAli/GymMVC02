using System.ComponentModel.DataAnnotations;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;

namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(100, MinimumLength =5, ErrorMessage = "Description must be between 5 and 100")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive number")]
        [Display(Name = "Price [EGP]")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration in days is required")]
        [Range(1, 365, ErrorMessage = "Duration must be a positive number between 1 and 365")]
        [Display(Name = "Duration [In Days]")]
        public int DurationDays { get; set; }

    }
}
