using MealPlanner.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MealPlanner.Web.Health;

public sealed class DatabaseHealthCheck(ApplicationContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext healthCheckContext, CancellationToken cancellationToken = default)
    {
        try
        {
            // A query, not CanConnectAsync (returns false and hides the error) or opening a connection (a pooled one opens without reaching the server).
            await context.Database.ExecuteSqlRawAsync("SELECT 1", cancellationToken);

            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            // The exception is only logged; the default response writer sends just the status.
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }
}
