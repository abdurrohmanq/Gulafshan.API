using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Addresses.Commands.DeleteAddress;

internal sealed class DeleteAddressCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<DeleteAddressCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteAddressCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Customer.ProfileRequired;

        // Address ES-sync emas — egasi tekshirilib, ExecuteUpdate bilan soft-delete (Pattern 3).
        var owner = await db.Addresses
            .Where(a => a.Id == request.Id)
            .Select(a => new { a.OwnerId, a.OwnerType })
            .FirstOrDefaultAsync(cancellationToken);

        if (owner is null)
            return DomainErrors.Address.NotFound;

        if (owner.OwnerType != AddressOwnerType.Customer || owner.OwnerId != customerId.Value)
            return DomainErrors.Address.Forbidden;

        await db.Addresses
            .Where(a => a.Id == request.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDeleted, true), cancellationToken);

        return Result.Deleted;
    }
}
