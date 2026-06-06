using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.SetPrimaryMedia;

internal sealed class SetPrimaryMediaCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<SetPrimaryMediaCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(
        SetPrimaryMediaCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var mediaList = await db.ProductMedias
            .Where(m => m.ProductId == request.ProductId)
            .ToListAsync(cancellationToken);

        var target = mediaList.FirstOrDefault(m => m.Id == request.MediaId);
        if (target is null)
            return DomainErrors.Media.NotFound;

        foreach (var item in mediaList)
            item.RemovePrimary();

        target.SetAsPrimary();

        await db.SaveChangesAsync(cancellationToken);
        return Result.Success;
    }
}
