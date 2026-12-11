using System.Diagnostics;
using MealPlanner.Data;
using MealPlanner.Web.Health;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MealPlanner.IntegrationTests;

// Not through the HTTP host: Program.cs migrates at startup, so a bad connection string stops it starting.
public sealed class DatabaseHealthCheckTests
{
    [Fact]
    public async Task CheckHealth_WhenDatabaseIsUnreachable_ReturnsUnhealthyWithinTheRegisteredTimeout()
    {
        // Arrange
        // TEST-NET-1 (RFC 5737) never answers, and with no Timeout= Npgsql would wait 15 s, so only the registered timeout ends it.
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=192.0.2.1;Port=5432;Database=x;Username=x;Password=secret"
            })
            .Build();

        await using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddData(configuration)
            .AddDatabaseHealthCheck()
            .BuildServiceProvider();

        var stopwatch = Stopwatch.StartNew();

        // Act
        HealthReport report = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), $"Took {stopwatch.Elapsed}");
        Assert.Equal(HealthStatus.Unhealthy, report.Status);
        Assert.Null(report.Entries["database"].Description);
        Assert.NotNull(report.Entries["database"].Exception);
    }
}
