using Microsoft.EntityFrameworkCore;
using mvc2.Context;
using mvc2.Entities;
using mvc2.Repositories.Interface;
using System.Linq.Expressions;

namespace mvc2.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext dbcontext;

        public TrainerRepository(GymDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbcontext.Trainers.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await dbcontext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await dbcontext.Sessions.AnyAsync(s => s.TrainerId == trainerId, ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbcontext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            dbcontext.Trainers.Remove(trainer);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return 0;
            }
        }
    }
}
