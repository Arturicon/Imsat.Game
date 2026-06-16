using Imsat.Game.Server.Model.DbContexts;
using Imsat.Game.Server.Model.Entities;
using Imsat.Game.Server.Settings;

namespace Imsat.Game.Server.Services.Implementation
{

    public class DbLogger : ILogger
    {
        private readonly LoggingDbContext _dbContext;
        private readonly LogConfig _logConfig;
        object _lock = new object();
        public DbLogger(LoggingDbContext dbContext, LogConfig logConfig)
        {
            _dbContext = dbContext;
            _logConfig = logConfig;
        }

        IDisposable ILogger.BeginScope<TState>(TState state)
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return _logConfig is not null && logLevel >= _logConfig.Default;
        }

        async void ILogger.Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            lock (_lock)
            {
                if (!this.IsEnabled(logLevel))
                    return;
                var message = formatter?.Invoke(state, exception);
                if (message != null)
                {
                    var log = new LogModel
                    {
                        CreationTimestampUtc = DateTime.UtcNow,
                        LogLevel = logLevel,
                        Message = message,
                        SessionId = Convert.ToInt32(GetArg("id", state))
                    };


                    //if(exception != null)
                    //    log.Detail = exception.ToString();  
                    _dbContext.Add(log);
                    _dbContext.SaveChanges();
                }
            }

        }

        private object? GetArg<TState>(string name, TState values) 
        {
            try
            {
                foreach (KeyValuePair<string, object> item in (dynamic)values)
                {
                    if (item.Key == name)
                        return item.Value;
                }
                return null;
            }
            catch { 
                return null;
            }
        }


    }
}
