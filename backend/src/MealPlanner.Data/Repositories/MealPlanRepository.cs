using MealPlanner.Application;
using MealPlanner.Application.Abstractions.Repositories;
using MealPlanner.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Data.Repositories;

internal sealed class MealPlanRepository(ApplicationContext context) : IMealPlanRepository
{
    public MealPlan Add(MealPlan mealPlan)
        => context.MealPlans.Add(mealPlan).Entity;

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        => context.MealPlans
            .AnyAsync(x => x.NormalizedName == name.ToNormalizedString(), cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, Guid excludeId, CancellationToken cancellationToken = default)
        => context.MealPlans
            .AnyAsync(x => x.NormalizedName == name.ToNormalizedString() && x.PublicId != excludeId, cancellationToken);

    public void Remove(MealPlan mealPlan)
        => context.MealPlans.Remove(mealPlan);

    public Task<MealPlan?> GetAsync(Guid id, CancellationToken cancellationToken = default)
        => Query()
            .SingleOrDefaultAsync(x => x.PublicId == id, cancellationToken);

    public Task<MealPlan?> GetWithTrackingAsync(Guid id, CancellationToken cancellationToken = default)
        => Query(tracking: true)
            .SingleOrDefaultAsync(x => x.PublicId == id, cancellationToken);

    public Task<(List<MealPlan> Items, int TotalCount)> GetPageAsync(string? searchTerm, int page, int count, CancellationToken cancellationToken = default)
        => Query().ToPageAsync(searchTerm, page, count, cancellationToken);

    private IQueryable<MealPlan> Query(bool tracking = false)
        => (tracking ? context.MealPlans.AsTracking() : context.MealPlans)
            .Include(x => x.Meals)
            .ThenInclude(x => x.Ingredients)
            .ThenInclude(x => x.Food);
}
