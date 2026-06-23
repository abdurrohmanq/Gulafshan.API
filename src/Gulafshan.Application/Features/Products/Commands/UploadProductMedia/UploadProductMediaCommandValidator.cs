using FluentValidation;
using Gulafshan.Application.Common.Constants;

namespace Gulafshan.Application.Features.Products.Commands.UploadProductMedia;

public sealed class UploadProductMediaCommandValidator : AbstractValidator<UploadProductMediaCommand>
{
    public UploadProductMediaCommandValidator()
    {
        RuleFor(x => x.VariantId)
            .Must(id => id == null || id != Guid.Empty)
            .WithMessage("VariantId bo'sh Guid bo'lishi mumkin emas.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("Fayl nomi bo'sh bo'lishi mumkin emas.");

        RuleFor(x => x.FileSize)
            .GreaterThan(0).WithMessage("Fayl hajmi 0 dan katta bo'lishi kerak.");

        RuleFor(x => x.ContentType)
            .Must(MediaLimits.IsSupported)
            .WithMessage("Qo'llab-quvvatlanmaydigan fayl formati.");

        RuleFor(x => x.FileSize)
            .LessThanOrEqualTo(MediaLimits.MaxImageSizeBytes)
            .When(x => MediaLimits.IsImage(x.ContentType))
            .WithMessage($"Rasm hajmi {MediaLimits.MaxImageSizeBytes / 1024 / 1024} MB dan oshmasligi kerak.");

        RuleFor(x => x.FileSize)
            .LessThanOrEqualTo(MediaLimits.MaxVideoSizeBytes)
            .When(x => MediaLimits.IsVideo(x.ContentType))
            .WithMessage($"Video hajmi {MediaLimits.MaxVideoSizeBytes / 1024 / 1024} MB dan oshmasligi kerak.");
    }
}
