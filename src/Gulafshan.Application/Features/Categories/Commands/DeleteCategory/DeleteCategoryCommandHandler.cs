using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Commands.DeleteCategory;

internal sealed class DeleteCategoryCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<DeleteCategoryCommand, ErrorOr<Deleted>>
{
    public async Task<ErrorOr<Deleted>> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        // Single round trip: existence + both guard checks via scalar subqueries
        var checks = await db.Categories
            .Where(c => c.Id == request.Id)
            .Select(c => new
            {
                HasChildren = db.Categories.Any(child => child.ParentId == c.Id),
                HasProducts = db.Products.Any(p => p.CategoryId == c.Id)
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (checks is null)
            return DomainErrors.Category.NotFound;

        if (checks.HasChildren)
            return DomainErrors.Category.HasChildren;

        if (checks.HasProducts)
            return DomainErrors.Category.HasProducts;

        await db.Categories
            .Where(c => c.Id == request.Id)
            .ExecuteUpdateAsync(
                calls => calls.SetProperty(c => c.IsDeleted, true),
                cancellationToken);

        return Result.Deleted;
    }
}
