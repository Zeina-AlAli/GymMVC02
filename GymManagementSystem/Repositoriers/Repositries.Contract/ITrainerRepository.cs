using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers.Repositries.Contract
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdWithCurrentSessionsAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);

    }
}
