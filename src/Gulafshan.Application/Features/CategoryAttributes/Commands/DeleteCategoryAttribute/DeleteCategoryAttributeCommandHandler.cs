using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.DeleteCategoryAttribute;

internal sealed class DeleteCategoryAttributeCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<DeleteCategoryAttributeCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteCategoryAttributeCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        // CategoryAttribute soft-delete emas — hard delete (ProductAttributeValue'lar cascade o'chadi).
        var affected = await db.CategoryAttributes
            .Where(a => a.Id == request.Id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected == 0
            ? DomainErrors.CategoryAttribute.NotFound
            : Result.Deleted;
    }
}
