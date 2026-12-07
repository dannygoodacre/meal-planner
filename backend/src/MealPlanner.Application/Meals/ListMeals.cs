using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using MealPlanner.Application.Abstractions.Repositories;
using MealPlanner.Application.Entities;
using MealPlanner.Application.Models;
using MealPlanner.Application.Queries;

namespace MealPlanner.Application.Meals;

public sealed record ListMealsQuery(string? SearchTerm, int Page, int Count) : IQuery<PagedResponse<MealResponse>>, ISearchTermRequest, IPagedRequest;

internal sealed class ListMeals(IMealRepository mealRepository) : IQueryHandler<ListMealsQuery, PagedResponse<MealResponse>>
{
    public async Task<IResult<PagedResponse<MealResponse>>> HandleAsync(ListMealsQuery query, CancellationToken ct)
    {
        (List<Meal> items, int totalCount) = await mealRepository.GetPageAsync(query.SearchTerm, query.Page, query.Count, ct);

        return new Success<PagedResponse<MealResponse>>(new PagedResponse<MealResponse>
        {
            Items = [.. items.Select(x => x.ToResponse())],
            Page = query.Page,
            TotalCount = totalCount
        });
    }
}
