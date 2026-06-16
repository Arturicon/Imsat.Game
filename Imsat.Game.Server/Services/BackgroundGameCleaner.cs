using Imsat.Game.Model;

namespace Imsat.Game.Server.Services
{
    public class BackgroundGameCleaner : BackgroundService
    {
        private readonly GameModel _gameModel;
        private readonly ILogger<BackgroundGameCleaner> _logger;

        public BackgroundGameCleaner(GameModel gameModel, ILogger<BackgroundGameCleaner> logger)
        {
            _gameModel = gameModel;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromHours(4));
                _logger.LogWarning($"Поиск неактульных игр");
                var games = _gameModel.GameSessions.ToList();
                for (int i = 0; i < games.Count; i++)
                {
                    var lifeTime = DateTime.UtcNow - games[i].TimeStartUtc;
                    if (lifeTime > TimeSpan.FromDays(1))
                    {
                        await _gameModel.DeleteGameSession(games[i].Id);
                        _logger.LogWarning($"Игра {games[i].Id} была удалена. Срок игры: ${lifeTime}");
                        games.RemoveAt(i);
                        i--;
                    }
                }
            }
        }
    }
}
