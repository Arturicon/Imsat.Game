using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Imsat.Game.Server.HealthCheck
{
    public class LivenesCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = new())
        {
            return Task.FromResult(HealthCheckResult.Healthy("Live"));
        }
    }
}
