using System.Collections.Concurrent;

namespace Imsat.Game.Server.Services
{
    public class BackgroundWorkerQueue
    {
        private readonly IServiceProvider _services;
        private readonly SemaphoreSlim _signal = new(0);
        private readonly ConcurrentQueue<Func<CancellationToken, Task>> _workItems = new();

        public BackgroundWorkerQueue(IServiceProvider services)
        {
            _services = services;
        }

        public async Task<Func<CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken)
        {
            await _signal.WaitAsync(cancellationToken);
            _workItems.TryDequeue(out var workItem);

            return workItem!;
        }
        public void QueueBackgroundWorkItem(Action<CancellationToken> workItem)
        {            
            if (workItem == null) throw new ArgumentNullException(nameof(workItem));
            QueueBackgroundWorkItem(ct =>Task.Run(() => workItem(ct), ct));            
        }
        public void QueueBackgroundWorkItem(Func<CancellationToken, Task> workItem)
        {
            if (workItem == null) throw new ArgumentNullException(nameof(workItem));

            _workItems.Enqueue(workItem);
            _signal.Release();
        }

        public void QueueBackgroundWorkItemScoped<T>(Func<T, CancellationToken, Task> workItem)
            where T : notnull
        {
            QueueBackgroundWorkItem(async cts =>
            {
                using var scope = _services.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<T>();
                await workItem(service, cts);
            });
        }

        public void QueueBackgroundWorkItemScoped<TService1, TService2>(
            Func<TService1, TService2, CancellationToken, Task> workItem)
            where TService1 : notnull
            where TService2 : notnull
        {
            QueueBackgroundWorkItem(async cts =>
            {
                using var scope = _services.CreateScope();
                await workItem(
                    scope.ServiceProvider.GetRequiredService<TService1>(),
                    scope.ServiceProvider.GetRequiredService<TService2>(),
                    cts);
            });
        }

        public void QueueBackgroundWorkItemScoped<TService1, TService2, TService3>(
            Func<TService1, TService2, TService3, CancellationToken, Task> workItem)
            where TService1 : notnull
            where TService2 : notnull
            where TService3 : notnull
        {
            QueueBackgroundWorkItem(async cts =>
            {
                using var scope = _services.CreateScope();
                await workItem(
                    scope.ServiceProvider.GetRequiredService<TService1>(),
                    scope.ServiceProvider.GetRequiredService<TService2>(),
                    scope.ServiceProvider.GetRequiredService<TService3>(),
                    cts);
            });
        }
    }
}
