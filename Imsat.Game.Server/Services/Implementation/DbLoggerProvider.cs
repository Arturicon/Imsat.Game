using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Settings;

namespace Imsat.Game.Server.Services.Implementation
{
    public class DbLoggerProvider : ILoggerProvider
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly LogConfig _logConfig;

        public DbLoggerProvider(IServiceProvider serviceProvider, LogConfig logConfig)
        {
            _serviceProvider = serviceProvider;
            _logConfig = logConfig;
        }

        ILogger ILoggerProvider.CreateLogger(string categoryName)
        {
            var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<LoggingDbContext>();
            return new DbLogger(dbContext, _logConfig);
        }

        void IDisposable.Dispose()
        {

        }
    }
}
