using ErrorOr;
using Gulafshan.Application.Features.Sellers.Common;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.CreateSeller;

public sealed record CreateSellerCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string? MiddleName,
    string Phone,
    Guid StoreId) : IRequest<ErrorOr<SellerResponse>>;
