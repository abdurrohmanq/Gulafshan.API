namespace Gulafshan.Application.Features.Products.Search;

/// <summary>
/// Qidiruv natijalarini saralash usuli.
/// </summary>
public enum ProductSortOption
{
    /// <summary>Matn mosligi (relevance). Qidiruv so'zi bo'lmasa — featured + popular.</summary>
    Relevance = 0,
    PriceAsc = 1,
    PriceDesc = 2,
    RatingDesc = 3,
    Newest = 4,
    Popular = 5
}
