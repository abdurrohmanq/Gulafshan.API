using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Common.Services;

internal sealed class ProductRatingRecalculator(IApplicationDbContext db)
    : IProductRatingRecalculator
{
    public async Task RecalculateAsync(Guid productId, CancellationToken cancellationToken)
    {
        // Global soft-delete filter o'chirilgan sharhlarni avtomatik chiqaradi.
        var stats = await db.Reviews
            .Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
            .GroupBy(r => 1)
            .Select(g => new { Average = g.Average(r => (decimal)r.Rating), Count = g.Count() })
            .FirstOrDefaultAsync(cancellationToken);

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        if (product is null)
            return;

        product.ApplyRating(stats?.Average ?? 0m, stats?.Count ?? 0);
    }
}
