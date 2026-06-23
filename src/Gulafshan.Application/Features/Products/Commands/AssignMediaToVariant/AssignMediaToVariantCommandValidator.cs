using FluentValidation;

namespace Gulafshan.Application.Features.Products.Commands.AssignMediaToVariant;

public sealed class AssignMediaToVariantCommandValidator : AbstractValidator<AssignMediaToVariantCommand>
{
    public AssignMediaToVariantCommandValidator()
    {
        RuleFor(x => x.VariantId)
            .Must(id => id == null || id != Guid.Empty)
            .WithMessage("VariantId bo'sh Guid bo'lishi mumkin emas.");
    }
}
