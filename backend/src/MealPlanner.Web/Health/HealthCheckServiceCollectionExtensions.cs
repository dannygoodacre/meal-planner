namespace MealPlanner.Web.Health;

public static class HealthCheckServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDatabaseHealthCheck()
        {
            // The timeout stops an unreachable database holding the request for Npgsql's longer connect timeout.
            services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", timeout: TimeSpan.FromSeconds(3));

            return services;
        }
    }
}
