using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Addresses.Commands.SetDefaultAddress;

internal sealed class SetDefaultAddressCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext)
    : IRequestHandler<SetDefaultAddressCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        SetDefaultAddressCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Customer.ProfileRequired;

        var addresses = await db.Addresses
            .Where(a => a.OwnerId == customerId.Value && a.OwnerType == AddressOwnerType.Customer)
            .ToListAsync(cancellationToken);

        var target = addresses.FirstOrDefault(a => a.Id == request.Id);
        if (target is null)
            return DomainErrors.Address.NotFound;

        foreach (var address in addresses)
        {
            if (address.Id == target.Id)
                address.SetAsDefault();
            else if (address.IsDefault)
                address.RemoveDefault();
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
