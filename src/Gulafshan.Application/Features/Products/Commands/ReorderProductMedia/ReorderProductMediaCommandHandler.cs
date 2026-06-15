using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.ReorderProductMedia;

internal sealed class ReorderProductMediaCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<ReorderProductMediaCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        ReorderProductMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var mediaList = await db.ProductMedias
            .Where(m => m.ProductId == request.ProductId)
            .ToListAsync(cancellationToken);

        foreach (var id in request.MediaIds)
        {
            var item = mediaList.FirstOrDefault(m => m.Id == id);
            if (item is null) continue;

            var order = request.MediaIds.IndexOf(id);
            item.UpdateSortOrder(order);

            if (order == 0)
                item.SetAsPrimary();
            else
                item.RemovePrimary();
        }

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
        product?.RequestReindex();

        await db.SaveChangesAsync(cancellationToken);
        return Result.Updated;
    }
}
