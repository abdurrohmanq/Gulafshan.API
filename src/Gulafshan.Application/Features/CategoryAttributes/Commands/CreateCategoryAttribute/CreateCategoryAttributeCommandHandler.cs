using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CategoryAttributeEntity = Gulafshan.Domain.Entities.CategoryAttribute;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.CreateCategoryAttribute;

internal sealed class CreateCategoryAttributeCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<CreateCategoryAttributeCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreateCategoryAttributeCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        if (request.Type == AttributeType.Select && request.Options.Count == 0)
            return DomainErrors.CategoryAttribute.OptionsRequired;

        var categoryExists = await db.Categories
            .AnyAsync(c => c.Id == request.CategoryId, cancellationToken);

        if (!categoryExists)
            return DomainErrors.Category.NotFound;

        var slugTaken = await db.CategoryAttributes.AnyAsync(
            a => a.CategoryId == request.CategoryId && a.Slug == request.Slug,
            cancellationToken);

        if (slugTaken)
            return DomainErrors.CategoryAttribute.SlugAlreadyExists;

        var attribute = CategoryAttributeEntity.Create(
            request.CategoryId,
            request.Name,
            request.Slug,
            request.Type,
            request.Options,
            request.Unit,
            request.SortOrder,
            request.IsRequired,
            request.IsFilterable);

        db.CategoryAttributes.Add(attribute);
        await db.SaveChangesAsync(cancellationToken);

        return attribute.Id;
    }
}
