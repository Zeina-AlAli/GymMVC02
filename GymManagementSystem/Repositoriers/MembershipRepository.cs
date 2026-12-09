using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers
{
    public class MembershipRepository : IMembershipRepository
    {
        public readonly GymContext _Dbcontext;
        public MembershipRepository(GymContext dbcontext)
        {
            _Dbcontext = dbcontext;
        }

        public Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
            return _Dbcontext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
