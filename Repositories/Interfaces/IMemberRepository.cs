using GymManagment.Entities;
using System.Linq.Expressions;

namespace GymManagment.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?>GetMemberWithMemberShipAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression <Func<Member, bool>> predicate, CancellationToken ct);
        Task<int>AddAsync (Member member, CancellationToken ct = default);
    }
}
