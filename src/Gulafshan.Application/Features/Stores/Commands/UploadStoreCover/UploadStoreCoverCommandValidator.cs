using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.Stores.Commands.UploadStoreCover;

public sealed class UploadStoreCoverCommandValidator : AbstractValidator<UploadStoreCoverCommand>
{
    public UploadStoreCoverCommandValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("Fayl nomi bo'sh bo'lishi mumkin emas.");

        RuleFor(x => x.FileSize)
            .GreaterThan(0).WithMessage("Fayl hajmi 0 dan katta bo'lishi kerak.")
            .LessThanOrEqualTo(MediaLimits.MaxImageSizeBytes)
            .WithMessage($"Rasm hajmi {MediaLimits.MaxImageSizeBytes / 1024 / 1024} MB dan oshmasligi kerak.");

        RuleFor(x => x.ContentType)
            .Must(MediaLimits.IsImage)
            .WithMessage("Faqat JPEG, PNG, WebP formatlar qo'llab-quvvatlanadi.");
    }
}
