using ErrorOr;
using Gulafshan.Application.Features.Stores.Queries.Models;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Queries.GetStoreById;

public sealed record GetStoreByIdQuery(Guid Id) : IRequest<ErrorOr<StoreModel>>;
