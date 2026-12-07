using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using MealPlanner.Application.Abstractions.Repositories;
using MealPlanner.Application.Entities;
using MealPlanner.Application.Models;
using MealPlanner.Application.Queries;

namespace MealPlanner.Application.MealPlans;

public sealed record ListMealPlansQuery(string? SearchTerm, int Page, int Count) : IQuery<PagedResponse<MealPlanResponse>>, ISearchTermRequest, IPagedRequest;

internal sealed class ListMealPlans(IMealPlanRepository mealPlanRepository) : IQueryHandler<ListMealPlansQuery, PagedResponse<MealPlanResponse>>
{
    public async Task<IResult<PagedResponse<MealPlanResponse>>> HandleAsync(ListMealPlansQuery query, CancellationToken ct)
    {
        (List<MealPlan> items, int totalCount) = await mealPlanRepository.GetPageAsync(query.SearchTerm, query.Page, query.Count, ct);

        return new Success<PagedResponse<MealPlanResponse>>(new PagedResponse<MealPlanResponse>
        {
            Items = [.. items.Select(x => x.ToResponse())],
            Page = query.Page,
            TotalCount = totalCount
        });
    }
}
