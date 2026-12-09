using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositoriers.Repositries.Contract
{
    public interface IMemberRepository
    {
        // Get all members with their Id 
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct= default );

        // Get member by Id
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipsAsync(int id, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);

        Task<Member?> FirstOrDefault(Expression<Func<Member, bool>> predicate, bool tracking= false, CancellationToken ct = default);
        Task<int> UpdateMemberAsync( CancellationToken ct = default);
        Task<int> DeleteAsync(Member member,CancellationToken ct = default);
    }
}
