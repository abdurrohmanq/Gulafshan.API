using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomerIdByUserId;

internal sealed class GetCustomerIdByUserIdQueryHandler(
    IApplicationDbContext db)
    : IRequestHandler<GetCustomerIdByUserIdQuery, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        GetCustomerIdByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var response = await db.Customers
            .AsNoTracking()
            .Where(c => c.UserId == request.UserId)
            .Select(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (response == Guid.Empty)
            return DomainErrors.Customer.NotFound;

        return response;
    }
}
