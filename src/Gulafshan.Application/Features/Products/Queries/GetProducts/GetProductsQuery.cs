using ErrorOr;
using Gulafshan.Application.Features.Products.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Products.Queries.GetProducts;

/// <summary>
/// Mahsulotlar ro'yxati. Nom (`Name contains`) va do'kon (`StoreId equals`) generik filter
/// orqali; narx oralig'i (asosiy variant bo'yicha) — MinPrice/MaxPrice bilan.
/// </summary>
public sealed record GetProductsQuery : FilteringRequest, IRequest<ErrorOr<PagedList<ProductModel>>>
{
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
}
