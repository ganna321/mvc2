using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Interface;

namespace mvc2.Repositories.Classes
{
    public class PlanRepository : IPlanRepositories
    {
        private readonly GymDbContext dbContext;

        public PlanRepository(GymDbContext dbContext) {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();       }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id],ct);        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try{
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
               }
    }
}
