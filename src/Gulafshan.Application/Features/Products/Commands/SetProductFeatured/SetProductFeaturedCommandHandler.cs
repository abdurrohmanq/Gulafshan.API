using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Products.Commands.SetProductFeatured;

internal sealed class SetProductFeaturedCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<SetProductFeaturedCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        SetProductFeaturedCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        // ES-sync: IsFeatured Elasticsearch'da rank/filtr maydoni. SetFeatured domain
        // event chiqaradi va outbox yozuvi bitta SaveChanges tranzaksiyasida atomar yoziladi —
        // shuning uchun tracked entity orqali (ExecuteUpdate bilan emas).
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
            return DomainErrors.Product.NotFound;

        product.SetFeatured(request.IsFeatured);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
