using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using IResult = DannyGoodacre.Results.IResult;
using MealPlanner.Application.Foods;
using MealPlanner.Application.Models;
using MealPlanner.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Web.Controllers;

[ApiController]
[Route("api/foods")]
public sealed class FoodController(ICommandHandler<AddFoodCommand, Guid> addFood,
                                  IQueryHandler<GetFoodQuery, FoodResponse> getFood,
                                  ICommandHandler<UpdateFoodCommand> updateFood,
                                  ICommandHandler<DeleteFoodCommand> deleteFood,
                                  IQueryHandler<ListFoodsQuery, PagedResponse<FoodResponse>> listFoods) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] AddFoodRequest request, CancellationToken cancellationToken)
    {
        IResult<Guid> result = await addFood.HandleAsync(request.ToCommand(), cancellationToken);

        return result is Success<Guid>(var value)
            ? CreatedAtAction(nameof(GetAsync), new { id = value }, value)
            : result.ToHttpResponse();
    }

    [HttpGet("{id:guid}")]
    [ActionName(nameof(GetAsync))]
    public async Task<IActionResult> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        IResult<FoodResponse> result = await getFood.HandleAsync(new GetFoodQuery(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateFoodRequest request, CancellationToken cancellationToken)
    {
        IResult result = await updateFood.HandleAsync(request.ToCommand(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        IResult result = await deleteFood.HandleAsync(new DeleteFoodCommand(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromQuery(Name = "q")] string? searchTerm, int page = 1, int count = 20, CancellationToken cancellationToken = default)
    {
        IResult<PagedResponse<FoodResponse>> result = await listFoods.HandleAsync(new ListFoodsQuery(searchTerm, page, count), cancellationToken);

        return result.ToHttpResponse();
    }
}
