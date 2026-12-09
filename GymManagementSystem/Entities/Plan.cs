using Microsoft.EntityFrameworkCore.Migrations;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;

        //[Required(ErrorMessage = "Description is required")]
        //[Length(1,100, ErrorMessage = "Description cannot exceed 100 characters")]
        public string Description { get; set; } = default!;

        //[Required(ErrorMessage = "Duration in days is required")]
        //[Range(1, 365, ErrorMessage = "Duration must be a positive number between 1 and 365")]
        public int DurationDays { get; set; }

        //[Required(ErrorMessage = "Price is required")]
        //[Range(0.01, 10000, ErrorMessage = "Price must be a positive number")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        // Navigation 
        public ICollection<MemberShip> PlanMembers { get; set; } = default!;
    }
}

   