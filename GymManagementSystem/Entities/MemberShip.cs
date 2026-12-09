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
        public Plan Plan { get; set; } = default!;

        [NotMapped]
        public string Status => StartDate > DateTime.UtcNow ? "Upcoming" : EndDate > DateTime.UtcNow ? "Active" : "Expired";
    }
}
