using MealPlanner.Application.MealPlans;
using MealPlanner.Application.Models;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Pipelines;

public sealed class ListMealPlansPipelineTests(PostgresFixture postgres) : PipelineTestBase(postgres)
{
    private async Task<PagedResponse<MealPlanResponse>> ListAsync(string? term, int page, int count)
        => (await QueryAsync<ListMealPlansQuery, PagedResponse<MealPlanResponse>>(new ListMealPlansQuery(term, page, count))).ShouldBeSuccess();

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsEverythingByName()
    {
        // Arrange
        await Host.SeedMealPlanAsync("Cheese");
        await Host.SeedMealPlanAsync("apple");
        await Host.SeedMealPlanAsync("Banana");

        // Act
        PagedResponse<MealPlanResponse> response = await ListAsync(null, 1, 20);

        // Assert
        Assert.Equal(["apple", "Banana", "Cheese"], response.Items.Select(x => x.Name));
        Assert.Equal(1, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsTheRequestedPage()
    {
        // Arrange
        await Host.SeedMealPlanAsync("Apple");
        await Host.SeedMealPlanAsync("Banana");
        await Host.SeedMealPlanAsync("Cheese");

        // Act
        PagedResponse<MealPlanResponse> response = await ListAsync(null, 2, 2);

        // Assert
        Assert.Equal("Cheese", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheMatchesByRelevance()
    {
        // Arrange
        await Host.SeedMealPlanAsync("Ripe banana");
        await Host.SeedMealPlanAsync("Banana bread");
        await Host.SeedMealPlanAsync("Cheese");

        // Act
        PagedResponse<MealPlanResponse> response = await ListAsync("banana", 1, 20);

        // Assert
        Assert.Equal(["Banana bread", "Ripe banana"], response.Items.Select(x => x.Name));
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheRequestedPageOfMatches()
    {
        // Arrange
        await Host.SeedMealPlanAsync("Banana 1");
        await Host.SeedMealPlanAsync("Banana 2");
        await Host.SeedMealPlanAsync("Banana 3");
        await Host.SeedMealPlanAsync("Cheese");

        // Act
        PagedResponse<MealPlanResponse> response = await ListAsync("banana", 2, 2);

        // Assert
        Assert.Equal("Banana 3", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenPageIsPastTheEnd_ReturnsNoItemsWithTheTotal()
    {
        // Arrange
        await Host.SeedMealPlanAsync("Banana");

        // Act
        PagedResponse<MealPlanResponse> response = await ListAsync(null, 3, 20);

        // Assert
        Assert.Empty(response.Items);
        Assert.Equal(3, response.Page);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermIsTooShort_ShortCircuitsBeforeTheDatabase()
    {
        // Act
        IResult<PagedResponse<MealPlanResponse>> result = await QueryAsync<ListMealPlansQuery, PagedResponse<MealPlanResponse>>(new ListMealPlansQuery("ab", 1, 20));

        // Assert
        result.ShouldBeInvalid().ShouldHaveErrorCode("SearchTerm", "MinimumLength");
        Assert.Empty(Host.DatabaseActivity.Commands);
    }
}
