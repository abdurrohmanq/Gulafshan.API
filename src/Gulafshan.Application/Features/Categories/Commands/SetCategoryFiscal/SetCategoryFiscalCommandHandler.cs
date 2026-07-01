using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Commands.SetCategoryFiscal;

internal sealed class SetCategoryFiscalCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<SetCategoryFiscalCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        SetCategoryFiscalCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            return DomainErrors.Category.NotFound;

        category.SetFiscalInfo(request.MxikCode, request.PackageCode, request.VatPercent);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
