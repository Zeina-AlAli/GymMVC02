using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositoriers.Repositries.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers
{
    public class MemberRepository : IMemberRepository
    {

        public GymContext _dbContext { get; }
        public MemberRepository(GymContext gymContext)
        {
            _dbContext = gymContext;
        }
        
     

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        
           => await _dbContext.Members.AsNoTracking().ToListAsync(ct); // Flat Entity
        

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m =>m.MemberPlans.Where(mp=>mp.EndDate >= DateTime.Now )
                .OrderBy(mp=>mp.StartDate)
                                .Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
           _dbContext.Members.Add(member);
           var result =await SaveAllAsync(ct);
           return result;
        }

        public async Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking? _dbContext.Members.FirstOrDefaultAsync(predicate, ct) : _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<int> UpdateMemberAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return SaveAllAsync(ct);
        }


        #region Helper Methods
        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                var result = await _dbContext.SaveChangesAsync(ct);
                return result;

            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine($"Concurrency error occurred while updating the member: {ex.Message}");
                return 0;
            }

        }

        #endregion
    }
}
