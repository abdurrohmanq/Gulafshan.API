using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Cart.Commands.RemoveFromCart;

internal sealed class RemoveFromCartCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<RemoveFromCartCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        RemoveFromCartCommand request,
        CancellationToken cancellationToken)
    {
        var userId = workContext.UserId;
        if (userId == Guid.Empty)
            return DomainErrors.Auth.NotAuthenticated;

        // CartItem soft-delete emas — to'g'ridan-to'g'ri hard delete (bitta so'rov).
        var affected = await db.CartItems
            .Where(c => c.UserId == userId && c.ProductVariantId == request.ProductVariantId)
            .ExecuteDeleteAsync(cancellationToken);

        return affected == 0
            ? DomainErrors.Cart.ItemNotFound
            : Result.Deleted;
    }
}
