using ErrorOr;
using Gulafshan.Application.Features.Orders.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Orders.Queries.GetStoreOrderItems;

/// <summary>Sotuvchining do'koniga tegishli buyurtma elementlari (seller paneli).</summary>
public sealed record GetStoreOrderItemsQuery
    : FilteringRequest, IRequest<ErrorOr<PagedList<StoreOrderItemModel>>>;
