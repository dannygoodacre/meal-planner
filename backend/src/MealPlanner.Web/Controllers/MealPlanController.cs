using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using IResult = DannyGoodacre.Results.IResult;
using MealPlanner.Application.MealPlans;
using MealPlanner.Application.Models;
using MealPlanner.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Web.Controllers;

[ApiController]
[Route("api/meal-plans")]
public sealed class MealPlanController(ICommandHandler<AddMealPlanCommand, Guid> addMealPlan,
                                      IQueryHandler<GetMealPlanQuery, MealPlanResponse> getMealPlan,
                                      ICommandHandler<UpdateMealPlanCommand> updateMealPlan,
                                      ICommandHandler<DeleteMealPlanCommand> deleteMealPlan,
                                      IQueryHandler<ListMealPlansQuery, PagedResponse<MealPlanResponse>> listMealPlans) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddMealPlanAsync([FromBody] AddMealPlanRequest request, CancellationToken cancellationToken)
    {
        IResult<Guid> result = await addMealPlan.HandleAsync(request.ToCommand(), cancellationToken);

        return result is Success<Guid>(var value)
            ? CreatedAtAction(nameof(GetAsync), new { id = value }, value)
            : result.ToHttpResponse();
    }

    [HttpGet("{id:guid}")]
    [ActionName(nameof(GetAsync))]
    public async Task<IActionResult> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        IResult<MealPlanResponse> result = await getMealPlan.HandleAsync(new GetMealPlanQuery(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] UpdateMealPlanRequest request, CancellationToken cancellationToken)
    {
        IResult result = await updateMealPlan.HandleAsync(request.ToCommand(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        IResult result = await deleteMealPlan.HandleAsync(new DeleteMealPlanCommand(id), cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromQuery(Name = "q")] string? searchTerm, int page = 1, int count = 20, CancellationToken cancellationToken = default)
    {
        IResult<PagedResponse<MealPlanResponse>> result = await listMealPlans.HandleAsync(new ListMealPlansQuery(searchTerm, page, count), cancellationToken);

        return result.ToHttpResponse();
    }
}
