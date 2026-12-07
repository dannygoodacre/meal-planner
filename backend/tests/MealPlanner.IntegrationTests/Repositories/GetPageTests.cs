using MealPlanner.Application.Entities;
using MealPlanner.IntegrationTests.Infrastructure;

namespace MealPlanner.IntegrationTests.Repositories;

public sealed class GetPageTests(PostgresFixture postgres) : RepositoryTestBase(postgres)
{
    private async Task<(List<string> Names, int TotalCount)> PageAsync(string kind, string? term, int page = 1, int count = 10)
    {
        var (items, totalCount) = await Host.InScopeAsync(sp => Repository(sp, kind).GetPageAsync(term, page, count, TestContext.Current.CancellationToken));

        return ([.. items.Select(x => x.Name)], totalCount);
    }

    private async Task<List<string>> SearchAsync(string kind, string term) => (await PageAsync(kind, term)).Names;

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenTermIsSubstring_ReturnsMatch(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Ripe banana");
        await SeedAsync(kind, "Cheese");

        // Act
        List<string> names = await SearchAsync(kind, "anan");

        // Assert
        Assert.Equal(["Ripe banana"], names);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenTermHasTypo_ReturnsMatchThroughTrigrams(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Banana");
        await SeedAsync(kind, "Cheese");

        // Act
        List<string> names = await SearchAsync(kind, "bananna");

        // Assert
        Assert.Equal(["Banana"], names);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenSomeMatchesArePrefixes_ReturnsPrefixMatchFirst(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Ripe banana");
        await SeedAsync(kind, "Dried banana");
        await SeedAsync(kind, "Banana bread");

        // Act
        List<string> names = await SearchAsync(kind, "banana");

        // Assert
        Assert.Equal(3, names.Count);
        Assert.Equal("Banana bread", names[0]);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenMoreMatchThanTheCount_ReturnsOnePageAndCountsEveryMatch(string kind)
    {
        // Arrange
        for (int i = 0; i < 12; i++)
        {
            await SeedAsync(kind, $"Banana {i:00}");
        }

        await SeedAsync(kind, "Cheese");

        // Act
        var (names, totalCount) = await PageAsync(kind, "banana", page: 2, count: 10);

        // Assert: equal relevance falls back to name order, so pages are stable.
        Assert.Equal(["Banana 10", "Banana 11"], names);
        Assert.Equal(12, totalCount);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenNoTerm_ReturnsEverythingByName(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Cheese");
        await SeedAsync(kind, "apple");
        await SeedAsync(kind, "Banana");

        // Act
        var (names, totalCount) = await PageAsync(kind, null, page: 1, count: 2);

        // Assert
        Assert.Equal(["apple", "Banana"], names);
        Assert.Equal(3, totalCount);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenPageIsPastTheEnd_ReturnsEmptyWithTheTotal(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Banana");

        // Act
        var (names, totalCount) = await PageAsync(kind, null, page: int.MaxValue, count: 100);

        // Assert
        Assert.Empty(names);
        Assert.Equal(1, totalCount);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenTermDiffersByCaseAndAccents_ReturnsMatch(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Crème brûlée");

        // Act
        List<string> names = await SearchAsync(kind, "CRÈME BRULEE");

        // Assert
        Assert.Equal(["Crème brûlée"], names);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenNothingMatches_ReturnsEmpty(string kind)
    {
        // Arrange
        await SeedAsync(kind, "Banana");

        // Act
        List<string> names = await SearchAsync(kind, "zzzzzz");

        // Assert
        Assert.Empty(names);
    }

    [Theory, MemberData(nameof(Kinds))]
    public async Task GetPageAsync_WhenTermIsShorterThanThreeCharacters_StillSearches(string kind)
    {
        // Arrange
        // The length rule lives in SearchTermValidator; the repository applies no minimum of its own.
        await SeedAsync(kind, "Rabbit");
        await SeedAsync(kind, "Cheese");

        // Act
        List<string> names = await SearchAsync(kind, "ab");

        // Assert
        Assert.Equal(["Rabbit"], names);
    }
}
