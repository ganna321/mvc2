using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Interface;
using System.Linq.Expressions;

namespace mvc2.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext dbcontext;

        public MemberShipRepository(GymDbContext dbcontext) {
            this.dbcontext = dbcontext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShips, bool>> expression, CancellationToken ct = default)
        {
            return await dbcontext.MemberShips.AnyAsync(expression, ct);      }
    }
}
