using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Wishlists.Queries.GetMyWishlist;

internal sealed class GetMyWishlistQueryHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<GetMyWishlistQuery, ErrorOr<IReadOnlyList<Guid>>>
{
    public async Task<ErrorOr<IReadOnlyList<Guid>>> Handle(
        GetMyWishlistQuery request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAuthenticated)
            return Error.Forbidden("Auth.Required", "Bu amal uchun tizimga kirish talab qilinadi.");

        var userId = workContext.UserId;

        IReadOnlyList<Guid> productIds = await db.Wishlists
            .AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.AddedAtUtc)
            .Select(w => w.ProductId)
            .ToListAsync(cancellationToken);

        return productIds.ToErrorOr();
    }
}
