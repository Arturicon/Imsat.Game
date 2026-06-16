using Imsat.Game.Server.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace Imsat.Game.Server.Model.DbContexts
{
    public class LoggingDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public LoggingDbContext(DbContextOptions<LoggingDbContext> opts, IConfiguration configuration) : base(opts)
        {
            _configuration = configuration;
        }
        public DbSet<LogModel> Logs { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("loggame");
        }
    }
}
