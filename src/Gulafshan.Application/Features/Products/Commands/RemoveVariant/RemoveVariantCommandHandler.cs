using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.RemoveVariant;

internal sealed class RemoveVariantCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<RemoveVariantCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        RemoveVariantCommand request,
        CancellationToken cancellationToken)
    {
        var variant = await db.ProductVariants
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == request.VariantId, cancellationToken);

        if (variant is null)
            return DomainErrors.Variant.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != variant.Product.StoreId)
            return DomainErrors.Variant.Forbidden;

        if (variant.IsDefault)
            return DomainErrors.Variant.CannotRemoveDefault;

        // Soft-delete — buyurtma tarixidagi havola buzilmasligi uchun (global filter chiqaradi).
        variant.IsDeleted = true;
        variant.Product.RequestReindex();

        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
