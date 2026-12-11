using MealPlanner.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MealPlanner.Web.Health;

public sealed class DatabaseHealthCheck(ApplicationContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext healthCheckContext, CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            // The exception is only logged; the default response writer sends just the status.
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
