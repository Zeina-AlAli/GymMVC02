using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Speciality { get; set; }

        // Navigation
        public ICollection<Session> TrainerSessions { get; set; } = default!;
    }
}
