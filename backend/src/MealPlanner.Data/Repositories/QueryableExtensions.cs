using MealPlanner.Application;
using MealPlanner.Application.Entities;
using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Data.Repositories;

internal static class QueryableExtensions
{
    /// <summary>
    /// Without a term, pages through everything by name. With one, pages through the name matches by relevance.
    /// </summary>
    public static async Task<(List<TEntity> Items, int TotalCount)> ToPageAsync<TEntity>(
        this IQueryable<TEntity> query,
        string? searchTerm,
        int page,
        int count,
        CancellationToken cancellationToken)
        where TEntity : PublicEntity
    {
        IOrderedQueryable<TEntity> ordered;

        if (string.IsNullOrEmpty(searchTerm))
        {
            ordered = query.OrderBy(x => x.NormalizedName);
        }
        else
        {
            string normalizedTerm = searchTerm.ToNormalizedString();

            query = query.Where(x =>
                x.NormalizedName.Contains(normalizedTerm)
                || EF.Functions.TrigramsSimilarity(x.NormalizedName, normalizedTerm) > 0.2);

            ordered = query
                .OrderByDescending(x =>
                    x.NormalizedName.StartsWith(normalizedTerm)
                        ? 1.0
                        : EF.Functions.TrigramsSimilarity(x.NormalizedName, normalizedTerm))
                .ThenBy(x => x.NormalizedName);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        // Clamped so a huge page number returns an empty page rather than overflowing.
        int skip = (int)Math.Min((long)(page - 1) * count, int.MaxValue);

        List<TEntity> items = await ordered
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(count)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
