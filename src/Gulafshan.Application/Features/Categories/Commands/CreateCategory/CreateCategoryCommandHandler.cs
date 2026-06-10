using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Commands.CreateCategory;

internal sealed class CreateCategoryCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<CreateCategoryCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var slugTaken = await db.Categories
            .AnyAsync(c => c.Slug == request.Slug, cancellationToken);

        if (slugTaken)
            return DomainErrors.Category.SlugAlreadyExists;

        if (request.ParentId is not null)
        {
            var parentExists = await db.Categories
                .AnyAsync(c => c.Id == request.ParentId, cancellationToken);

            if (!parentExists)
                return DomainErrors.Category.ParentNotFound;
        }

        var category = Category.Create(
            request.Name, request.NameRu, request.NameEn, request.NameKa,
            request.Slug, request.Description, request.ParentId,
            request.SortOrder, request.RequiresCareGuide);

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}
