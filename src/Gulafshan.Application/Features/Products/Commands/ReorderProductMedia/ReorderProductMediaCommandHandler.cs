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
    : IRequestHandler<ReorderProductMediaCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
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

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success;
    }
}
