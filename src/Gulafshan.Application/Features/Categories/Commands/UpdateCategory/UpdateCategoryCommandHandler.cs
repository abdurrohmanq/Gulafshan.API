using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Categories.Commands.UpdateCategory;

internal sealed class UpdateCategoryCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateCategoryCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (category is null)
            return DomainErrors.Category.NotFound;

        var slugTaken = await db.Categories
            .AnyAsync(c => c.Slug == request.Slug && c.Id != request.Id, cancellationToken);

        if (slugTaken)
            return DomainErrors.Category.SlugAlreadyExists;

        var parentValidation = await ValidateParentAsync(request, cancellationToken);
        if (parentValidation.IsError)
            return parentValidation.Errors;

        category.Update(
            request.Name, request.NameRu, request.NameEn, request.NameKa,
            request.Slug, request.Description, request.ParentId,
            request.SortOrder, request.IsActive, request.RequiresCareGuide);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }

    private async Task<ErrorOr<Success>> ValidateParentAsync(
        UpdateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        if (request.ParentId is null)
            return Result.Success;

        if (request.ParentId == request.Id)
            return DomainErrors.Category.CircularParent;

        var parentLinks = await db.Categories
            .AsNoTracking()
            .Select(c => new { c.Id, c.ParentId })
            .ToDictionaryAsync(c => c.Id, c => c.ParentId, cancellationToken);

        if (!parentLinks.ContainsKey(request.ParentId.Value))
            return DomainErrors.Category.ParentNotFound;

        return CreatesCycle(request.Id, request.ParentId.Value, parentLinks)
            ? DomainErrors.Category.CircularParent
            : Result.Success;
    }

    private static bool CreatesCycle(
        Guid categoryId,
        Guid newParentId,
        IReadOnlyDictionary<Guid, Guid?> parentLinks)
    {
        Guid? current = newParentId;

        while (current is not null)
        {
            if (current == categoryId)
                return true;

            current = parentLinks.GetValueOrDefault(current.Value);
        }

        return false;
    }
}
