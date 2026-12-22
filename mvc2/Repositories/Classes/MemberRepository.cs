using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Interface;
using System.Linq.Expressions;

namespace mvc2.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbcontext;

        public MemberRepository(GymDbContext dbcontext) {
            this.dbcontext = dbcontext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
             dbcontext.Members.Add(entity);
            return await SaveAsync(ct);
        }
        

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
return await dbcontext.Members.AnyAsync(exp, ct);

        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            dbcontext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Members.AsNoTracking().ToListAsync(ct);     
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Members.FindAsync(id, ct);        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
return await dbcontext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);        }

        private async Task<int> SaveAsync(CancellationToken ct=default)
        {
            try
            {
                return await dbcontext.SaveChangesAsync();
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
