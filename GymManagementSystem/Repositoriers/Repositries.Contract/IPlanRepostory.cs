using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositoriers.Repositries.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
