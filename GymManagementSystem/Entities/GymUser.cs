using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public int MyProperty { get; set; }
        public string Email { get; set; } = default!;
        public int Phone { get; set; }
        public Address Address { get; set; } = default!;
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }

    }
}
