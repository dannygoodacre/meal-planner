using MealPlanner.Application.Meals;
using MealPlanner.Application.Models;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Pipelines;

public sealed class ListMealsPipelineTests(PostgresFixture postgres) : PipelineTestBase(postgres)
{
    private async Task<PagedResponse<MealResponse>> ListAsync(string? term, int page, int count)
        => (await QueryAsync<ListMealsQuery, PagedResponse<MealResponse>>(new ListMealsQuery(term, page, count))).ShouldBeSuccess();

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsEverythingByName()
    {
        // Arrange
        await Host.SeedMealAsync("Cheese");
        await Host.SeedMealAsync("apple");
        await Host.SeedMealAsync("Banana");

        // Act
        PagedResponse<MealResponse> response = await ListAsync(null, 1, 20);

        // Assert
        Assert.Equal(["apple", "Banana", "Cheese"], response.Items.Select(x => x.Name));
        Assert.Equal(1, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenNoTerm_ReturnsTheRequestedPage()
    {
        // Arrange
        await Host.SeedMealAsync("Apple");
        await Host.SeedMealAsync("Banana");
        await Host.SeedMealAsync("Cheese");

        // Act
        PagedResponse<MealResponse> response = await ListAsync(null, 2, 2);

        // Assert
        Assert.Equal("Cheese", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.Page);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheMatchesByRelevance()
    {
        // Arrange
        await Host.SeedMealAsync("Ripe banana");
        await Host.SeedMealAsync("Banana bread");
        await Host.SeedMealAsync("Cheese");

        // Act
        PagedResponse<MealResponse> response = await ListAsync("banana", 1, 20);

        // Assert
        Assert.Equal(["Banana bread", "Ripe banana"], response.Items.Select(x => x.Name));
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermMatches_ReturnsTheRequestedPageOfMatches()
    {
        // Arrange
        await Host.SeedMealAsync("Banana 1");
        await Host.SeedMealAsync("Banana 2");
        await Host.SeedMealAsync("Banana 3");
        await Host.SeedMealAsync("Cheese");

        // Act
        PagedResponse<MealResponse> response = await ListAsync("banana", 2, 2);

        // Assert
        Assert.Equal("Banana 3", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenPageIsPastTheEnd_ReturnsNoItemsWithTheTotal()
    {
        // Arrange
        await Host.SeedMealAsync("Banana");

        // Act
        PagedResponse<MealResponse> response = await ListAsync(null, 3, 20);

        // Assert
        Assert.Empty(response.Items);
        Assert.Equal(3, response.Page);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task HandleAsync_WhenTermIsTooShort_ShortCircuitsBeforeTheDatabase()
    {
        // Act
        IResult<PagedResponse<MealResponse>> result = await QueryAsync<ListMealsQuery, PagedResponse<MealResponse>>(new ListMealsQuery("ab", 1, 20));

        // Assert
        result.ShouldBeInvalid().ShouldHaveErrorCode("SearchTerm", "MinimumLength");
        Assert.Empty(Host.DatabaseActivity.Commands);
    }
}
