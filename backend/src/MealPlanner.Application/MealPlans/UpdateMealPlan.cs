using DannyGoodacre.Cqrs;
using DannyGoodacre.Results;
using MealPlanner.Application.Abstractions.Repositories;
using MealPlanner.Application.Commands;
using MealPlanner.Application.Entities;
using MealPlanner.Application.Meals;
using MealPlanner.Application.Models;

namespace MealPlanner.Application.MealPlans;

public sealed record UpdateMealPlanCommand : IStateCommand, IPublicIdRequest, IMealPlanDetails
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required List<UpdateMealPlanMealRequest> Meals { get; init; }

    IReadOnlyCollection<IMealDetails> IMealPlanDetails.Meals => Meals;
}

internal sealed class UpdateMealPlan(IFoodRepository foodRepository, IMealPlanRepository mealPlanRepository) : ICommandHandler<UpdateMealPlanCommand>
{
    public async Task<IResult> HandleAsync(UpdateMealPlanCommand command, CancellationToken ct)
    {
        MealPlan? mealPlan = await mealPlanRepository.GetWithTrackingAsync(command.Id, ct);

        if (mealPlan is null)
        {
            return new NotFound();
        }

        if (await mealPlanRepository.ExistsByNameAsync(command.Name, command.Id, ct))
        {
            return new Conflict("A meal plan with the same name already exists");
        }

        List<Guid> foodIds = [.. command.Meals.SelectMany(x => x.Ingredients).Select(x => x.FoodId).Distinct()];

        Dictionary<Guid, int> foodIdMap = await foodRepository.GetIdMappingAsync(foodIds, ct);

        List<Guid> missingFoodIds = [.. foodIds.Except(foodIdMap.Keys)];

        if (missingFoodIds.Count > 0)
        {
            return new DomainError($"The following foods are missing: {string.Join(", ", missingFoodIds)}.");
        }

        Dictionary<Guid, MealPlanMeal> unmatchedMeals = mealPlan.Meals.ToDictionary(x => x.PublicId);

        List<Guid> missingMealIds = [];

        foreach (var (incoming, position) in command.Meals.Select((x, i) => (x, i)))
        {
            IEnumerable<MealPlanIngredient> ingredients = incoming.Ingredients.Select((x, i) => new MealPlanIngredient
            {
                FoodId = foodIdMap[x.FoodId],
                Quantity = x.Quantity,
                Position = i
            });

            if (incoming.Id is not { } id || id == Guid.Empty)
            {
                mealPlan.Meals.Add(MealPlanMeal.Create(incoming.Name, position, ingredients));
            }
            else if (unmatchedMeals.Remove(id, out MealPlanMeal? existing))
            {
                existing.Name = incoming.Name;
                existing.Position = position;

                existing.SetIngredients(ingredients);
            }
            else
            {
                missingMealIds.Add(id);
            }
        }

        if (missingMealIds.Count > 0)
        {
            return new DomainError($"The following meals were not found in the meal plan: {string.Join(", ", missingMealIds)}.");
        }

        foreach (MealPlanMeal removed in unmatchedMeals.Values)
        {
            mealPlan.Meals.Remove(removed);
        }

        mealPlan.Name = command.Name;

        return new Success();
    }
}
