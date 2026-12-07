using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;

namespace MealPlanner.Application.Queries;

public interface IPagedRequest
{
    int Page { get; }

    int Count { get; }
}

internal sealed class PagedRequestValidator<T> : IValidator<T> where T : IRequest, IPagedRequest
{
    public void Validate(T request, ValidationState validationState)
    {
        validationState.IsPositive(request.Page, nameof(request.Page));

        if (validationState.IsPositive(request.Count, nameof(request.Count)))
        {
            validationState.IsLessThanOrEqualTo(request.Count, nameof(request.Count), 100);
        }
    }
}
