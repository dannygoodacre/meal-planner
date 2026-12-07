using MealPlanner.Application.Foods;
using MealPlanner.Application.Models;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Pipelines;

public sealed class ListFoodsPipelineTests(PostgresFixture postgres) : PipelineTestBase(postgres)
{
    private async Task<PagedResponse<FoodResponse>> ListAsync(string? term, int page, int count)
        => (await QueryAsync<ListFoodsQuery, PagedResponse<FoodResponse>>(new ListFoodsQuery(term, page, count))).ShouldBeSuccess();

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsEverythingByName()
    {
        // Arrange
        await Host.SeedFoodAsync("Cheese");
        await Host.SeedFoodAsync("apple");
        await Host.SeedFoodAsync("Banana");

        // Act
        PagedResponse<FoodResponse> response = await ListAsync(null, 1, 20);

        // Assert
        Assert.Equal(["apple", "Banana", "Cheese"], response.Items.Select(x => x.Name));
        Assert.Equal(1, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsTheRequestedPage()
    {
        // Arrange
        await Host.SeedFoodAsync("Apple");
        await Host.SeedFoodAsync("Banana");
        await Host.SeedFoodAsync("Cheese");

        // Act
        PagedResponse<FoodResponse> response = await ListAsync(null, 2, 2);

        // Assert
        Assert.Equal("Cheese", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheMatchesByRelevance()
    {
        // Arrange
        await Host.SeedFoodAsync("Ripe banana");
        await Host.SeedFoodAsync("Banana bread");
        await Host.SeedFoodAsync("Cheese");

        // Act
        PagedResponse<FoodResponse> response = await ListAsync("banana", 1, 20);

        // Assert
        Assert.Equal(["Banana bread", "Ripe banana"], response.Items.Select(x => x.Name));
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheRequestedPageOfMatches()
    {
        // Arrange
        await Host.SeedFoodAsync("Banana 1");
        await Host.SeedFoodAsync("Banana 2");
        await Host.SeedFoodAsync("Banana 3");
        await Host.SeedFoodAsync("Cheese");

        // Act
        PagedResponse<FoodResponse> response = await ListAsync("banana", 2, 2);

        // Assert
        Assert.Equal("Banana 3", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenPageIsPastTheEnd_ReturnsNoItemsWithTheTotal()
    {
        // Arrange
        await Host.SeedFoodAsync("Banana");

        // Act
        PagedResponse<FoodResponse> response = await ListAsync(null, 3, 20);

        // Assert
        Assert.Empty(response.Items);
        Assert.Equal(3, response.Page);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermIsTooShort_ShortCircuitsBeforeTheDatabase()
    {
        // Act
        IResult<PagedResponse<FoodResponse>> result = await QueryAsync<ListFoodsQuery, PagedResponse<FoodResponse>>(new ListFoodsQuery("ab", 1, 20));

        // Assert
        result.ShouldBeInvalid().ShouldHaveErrorCode("SearchTerm", "MinimumLength");
        Assert.Empty(Host.DatabaseActivity.Commands);
    }
}
