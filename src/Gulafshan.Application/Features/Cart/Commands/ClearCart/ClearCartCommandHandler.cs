using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Commands.ClearCart;

internal sealed class ClearCartCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<ClearCartCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        ClearCartCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        await db.CartItems
            .Where(c => c.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result.Deleted;
    }
}
