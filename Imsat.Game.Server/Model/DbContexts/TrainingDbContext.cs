using Imsat.Game.Server.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace Imsat.Game.Server.Model.DbContexts
{
    public class TrainingDbContext : DbContext
    {
        public TrainingDbContext(DbContextOptions<TrainingDbContext> opts) : base(opts)
        {

        }

        public DbSet<TrainingTemplate> Templates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("trainings");
            modelBuilder.Entity<TrainingTemplate>().HasIndex(x => x.Name).IsUnique();
        }
    }
}
