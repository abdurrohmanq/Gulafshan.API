using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.CreateSeller;

public sealed record CreateSellerCommand(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Phone,
    Guid StoreId) : IRequest<ErrorOr<Guid>>;
