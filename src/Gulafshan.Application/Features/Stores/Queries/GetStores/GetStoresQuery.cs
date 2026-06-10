using ErrorOr;
using Gulafshan.Application.Features.Stores.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Queries.GetStores;

public sealed record GetStoresQuery : FilteringRequest, IRequest<ErrorOr<PagedList<StoreModel>>>;
