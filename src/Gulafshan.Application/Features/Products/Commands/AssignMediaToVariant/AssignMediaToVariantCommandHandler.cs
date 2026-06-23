using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.AssignMediaToVariant;

internal sealed class AssignMediaToVariantCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<AssignMediaToVariantCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        AssignMediaToVariantCommand request,
        CancellationToken cancellationToken)
    {
        if (workContext.StoreId is null)
            return DomainErrors.Auth.SellerRequired;

        var storeId = workContext.StoreId.Value;

        // Media ni va product egasini bitta so'rovda tekshirish
        var ownerCheck = await db.ProductMedias
            .Where(m => m.Id == request.MediaId && m.ProductId == request.ProductId)
            .Select(m => new { m.Id, ProductStoreId = m.Product.StoreId })
            .FirstOrDefaultAsync(cancellationToken);

        if (ownerCheck is null)
            return DomainErrors.Media.NotFound;

        if (ownerCheck.ProductStoreId != storeId)
            return DomainErrors.Product.Forbidden;

        // Variant berilgan bo'lsa, bu productga tegishliligini tekshirish
        if (request.VariantId.HasValue)
        {
            var variantBelongs = await db.ProductVariants
                .AnyAsync(
                    v => v.Id == request.VariantId.Value && v.ProductId == request.ProductId,
                    cancellationToken);

            if (!variantBelongs)
                return DomainErrors.Media.VariantNotBelongToProduct;
        }

        // ExecuteUpdateAsync: ProductMedia da domain event yo'q — tracked entity shart emas
        await db.ProductMedias
            .Where(m => m.Id == request.MediaId)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(m => m.VariantId, request.VariantId),
                cancellationToken);

        return Result.Updated;
    }
}
