using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.CategoryAttributes.Commands.UpdateCategoryAttribute;

internal sealed class UpdateCategoryAttributeCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<UpdateCategoryAttributeCommand, ErrorOr<Updated>>
{
    public async Task<ErrorOr<Updated>> Handle(
        UpdateCategoryAttributeCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        if (request.Type == AttributeType.Select && request.Options.Count == 0)
            return DomainErrors.CategoryAttribute.OptionsRequired;

        var attribute = await db.CategoryAttributes
            .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

        if (attribute is null)
            return DomainErrors.CategoryAttribute.NotFound;

        var slugTaken = await db.CategoryAttributes.AnyAsync(
            a => a.CategoryId == attribute.CategoryId
                 && a.Slug == request.Slug
                 && a.Id != request.Id,
            cancellationToken);

        if (slugTaken)
            return DomainErrors.CategoryAttribute.SlugAlreadyExists;

        attribute.Update(
            request.Name,
            request.Slug,
            request.Type,
            request.Options,
            request.Unit,
            request.SortOrder,
            request.IsRequired,
            request.IsFilterable);

        await db.SaveChangesAsync(cancellationToken);

        return Result.Updated;
    }
}
