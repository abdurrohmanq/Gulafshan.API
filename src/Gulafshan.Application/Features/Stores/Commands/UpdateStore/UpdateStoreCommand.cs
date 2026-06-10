using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.UpdateStore;

public sealed record UpdateStoreCommand(
    Guid Id,
    string Name,
    string Description,
    string Slug,
    string PhoneNumber,
    string? Email,
    string? About) : IRequest<ErrorOr<Updated>>;
