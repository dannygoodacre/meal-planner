using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using MealPlanner.Application.Abstractions.Repositories;
using MealPlanner.Application.Entities;
using MealPlanner.Application.Models;
using MealPlanner.Application.Queries;

namespace MealPlanner.Application.Foods;

public sealed record ListFoodsQuery(string? SearchTerm, int Page, int Count) : IQuery<PagedResponse<FoodResponse>>, ISearchTermRequest, IPagedRequest;

internal sealed class ListFoods(IFoodRepository foodRepository) : IQueryHandler<ListFoodsQuery, PagedResponse<FoodResponse>>
{
    public async Task<IResult<PagedResponse<FoodResponse>>> HandleAsync(ListFoodsQuery query, CancellationToken ct)
    {
        (List<Food> items, int totalCount) = await foodRepository.GetPageAsync(query.SearchTerm, query.Page, query.Count, ct);

        return new Success<PagedResponse<FoodResponse>>(new PagedResponse<FoodResponse>
        {
            Items = [.. items.Select(x => x.ToResponse())],
            Page = query.Page,
            TotalCount = totalCount
        });
    }
}
