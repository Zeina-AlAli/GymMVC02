using Microsoft.EntityFrameworkCore.Migrations;

namespace GymManagementSystem.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        // Navigation 
        public ICollection<MemberShip> PlanMembers { get; set; } = default!;
    }
}

   