namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        // Navigation
        public ICollection<MemberShip> MemberPlans { get; set; } = default!;
    }
}
