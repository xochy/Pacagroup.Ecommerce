using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Pacagroup.Ecommerce.Services.WebApi.Modules.HealthCheck
{
    public class HealthCheckCustom : IHealthCheck
    {
        private readonly Random _random = new Random();
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var responseTime = _random.Next(1, 1000); // Simulate a random response time between 1 and 1000 ms

            if (responseTime < 100)
            {
                return Task.FromResult(HealthCheckResult.Healthy("Healthy result from HealtCheckCustom"));
            }
            else if (responseTime < 500)
            {
                return Task.FromResult(HealthCheckResult.Degraded("Degraded result from HealtCheckCustom"));
            }
            else
            {
                return Task.FromResult(HealthCheckResult.Unhealthy("Unhealthy result from HealtCheckCustom"));
            }
        }
    }
}
