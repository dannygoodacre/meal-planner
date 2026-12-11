using System.Net;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Http;

public sealed class HealthTests(PostgresFixture postgres) : HttpTestBase(postgres)
{
    [Fact]
    public async Task Get_WhenDatabaseIsReachable_ReturnsHealthy()
    {
        // Act
        HttpResponseMessage response = await Client.GetAsync("/api/health", Ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(Ct));
    }
}
