using System.Net;
using MealPlanner.Application.Models;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Http;

public sealed class ListTests(PostgresFixture postgres) : HttpTestBase(postgres)
{
    private async Task<PagedResponse<FoodResponse>> GetPageAsync(string uri)
    {
        HttpResponseMessage response = await Client.GetAsync(uri, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return await ReadJsonAsync<PagedResponse<FoodResponse>>(response);
    }

    [Fact]
    public async Task Get_WhenNoParameters_ReturnsTheFirstPage()
    {
        // Arrange
        await Host.SeedFoodAsync("Banana");
        await Host.SeedFoodAsync("Apple");

        // Act
        PagedResponse<FoodResponse> page = await GetPageAsync("/api/foods");

        // Assert
        Assert.Equal(["Apple", "Banana"], page.Items.Select(x => x.Name));
        Assert.Equal(1, page.Page);
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    public async Task Get_WhenPageAndCountGiven_ReturnsThatPage()
    {
        // Arrange
        await Host.SeedFoodAsync("Banana");
        await Host.SeedFoodAsync("Apple");

        // Act
        PagedResponse<FoodResponse> page = await GetPageAsync("/api/foods?page=2&count=1");

        // Assert
        Assert.Equal("Banana", Assert.Single(page.Items).Name);
        Assert.Equal(2, page.Page);
        Assert.Equal(2, page.TotalCount);
    }

    [Fact]
    public async Task Get_WhenTermGiven_ReturnsTheMatches()
    {
        // Arrange
        await Host.SeedFoodAsync("Banana");
        await Host.SeedFoodAsync("Walnut");

        // Act
        PagedResponse<FoodResponse> page = await GetPageAsync("/api/foods?q=ban");

        // Assert
        Assert.Equal("Banana", Assert.Single(page.Items).Name);
        Assert.Equal(1, page.TotalCount);
    }

    [Theory]
    [InlineData("/api/foods?count=0")]
    [InlineData("/api/foods?q=ba")]
    public async Task Get_WhenParametersAreInvalid_ReturnsBadRequest(string uri)
    {
        // Act
        HttpResponseMessage response = await Client.GetAsync(uri, Ct);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
