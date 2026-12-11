using System.Diagnostics;
using MealPlanner.Data;
using MealPlanner.Web.Health;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MealPlanner.IntegrationTests;

// Not through the HTTP host: Program.cs migrates at startup, so a bad connection string stops it starting.
public sealed class DatabaseHealthCheckTests
{
    [Fact]
    public async Task CheckHealth_WhenDatabaseIsUnreachable_ReturnsUnhealthyQuickly()
    {
        // Arrange
        // A non-routable address, so the connection attempt hangs until the 1 second connect timeout.
        DbContextOptions<ApplicationContext> options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseNpgsql("Host=10.255.255.1;Port=5432;Database=x;Username=x;Password=secret;Timeout=1")
            .Options;

        await using ApplicationContext context = new(options);

        var check = new DatabaseHealthCheck(context);

        var stopwatch = Stopwatch.StartNew();

        // Act
        HealthCheckResult result = await check.CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken);

        // Assert
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5));
        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.Null(result.Description);
        Assert.Null(result.Exception);
    }
}
