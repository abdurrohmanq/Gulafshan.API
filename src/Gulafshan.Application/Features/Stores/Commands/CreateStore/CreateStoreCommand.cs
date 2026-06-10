using ErrorOr;
using Gulafshan.Application.Features.Stores.Common;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.CreateStore;

public sealed record CreateStoreCommand(
    string Name,
    string Description,
    string Slug,
    string PhoneNumber,
    string? Email,
    string? About,
    StoreAddressData Address) : IRequest<ErrorOr<Guid>>;
