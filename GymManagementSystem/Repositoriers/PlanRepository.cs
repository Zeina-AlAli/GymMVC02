using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Repositoriers
{
    public class PlanRepository : IPlanRepository
    {
        private GymContext _dbcontext ;
        public PlanRepository(GymContext dbcontext)
        {
            _dbcontext = dbcontext;
        }


        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct)
        {
            var plans = await _dbcontext.Plans.AsNoTracking().ToListAsync();
            return plans;
        }
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync( [id], ct);
        }

    }
}
