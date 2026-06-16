using Imsat.Game.Server.Model.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.Internal;

namespace Imsat.Game.Server.Model.DbContexts
{

    public class GamePlanDbContext : DbContext
    {
        public GamePlanDbContext(DbContextOptions<GamePlanDbContext> opts) : base(opts)
        {
            //Database.EnsureDeleted();
            //Database.EnsureCreated();
        }

        public DbSet<GamePlan> Games { get; set; }
        public DbSet<GameMember> Members { get; set; }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<FileModel> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("cztgame");
        }
    }
}
