using Imsat.Game.Server.Model.DbContexts;

namespace Imsat.Game.Server.Services
{
    public sealed class BackgroundLogCleaner : IScopedProcessingService
    {
        private LoggingDbContext _logDb;

        public BackgroundLogCleaner(LoggingDbContext logDb)
        {
            _logDb = logDb;
        }
        public async Task DoWorkAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromHours(1));
                var games = _logDb.Logs.ToList();
                for (int i = 0; i < games.Count; i++)
                {
                    var lifeTime = DateTime.UtcNow - games[i].CreationTimestampUtc;
                    if (lifeTime < TimeSpan.FromDays(30))
                    {
                        games.RemoveAt(i);
                        i--;
                    }
                }
                _logDb.RemoveRange(games);
                await _logDb.SaveChangesAsync();
            }
        }
    }
}
