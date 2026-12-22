using mvc2.Entities;
using System.Linq.Expressions;

namespace mvc2.Repositories.Interface
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShips,bool>>expression ,CancellationToken ct=default);
    }
}
