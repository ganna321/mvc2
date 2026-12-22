using Microsoft.EntityFrameworkCore;
using mvc2.Entities;
using System.Reflection;

namespace mvc2.Context
{
    public class GymDbContext: DbContext
    {
    public GymDbContext(DbContextOptions<GymDbContext> options):base(options) { 
        
        }
      
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        #region Dbsets
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShips> MemberShips { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }

        #endregion
    }
}
