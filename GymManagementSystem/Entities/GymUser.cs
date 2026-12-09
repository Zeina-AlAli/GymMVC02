using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Address Address { get; set; } = default!;
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }

    }
}
