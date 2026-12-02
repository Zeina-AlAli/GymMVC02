using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers.Repositries.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
