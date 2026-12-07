namespace MealPlanner.Application.Models;

public sealed record PagedResponse<TResponse>
{
    public required List<TResponse> Items { get; init; }

    public required int Page { get; init; }

    public required int TotalCount { get; init; }
}
