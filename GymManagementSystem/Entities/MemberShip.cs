using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace GymManagementSystem.Entities
{
    public class MemberShip : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan PLan { get; set; } = default!;

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcomping" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
