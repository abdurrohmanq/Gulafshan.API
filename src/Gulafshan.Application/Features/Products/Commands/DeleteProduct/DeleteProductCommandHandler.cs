using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.DeleteProduct;

internal sealed class DeleteProductCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<DeleteProductCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        // ES-sync istisnosi: Product Elasticsearch'ga sinxronlanadi, shuning uchun
        // soft-delete tracked entity orqali (MarkDeleted) bajariladi — bu domain event
        // chiqaradi va outbox yozuvi bitta SaveChanges tranzaksiyasida atomar yoziladi.
        // ExecuteUpdate bu yerda ishlamaydi (tracked entity bo'lmasa event chiqmaydi).
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        if (!workContext.IsAdmin && workContext.StoreId != product.StoreId)
            return DomainErrors.Product.Forbidden;

        product.MarkDeleted();
        await db.SaveChangesAsync(cancellationToken);

        return Result.Deleted;
    }
}
