using FluentValidation;
using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Features.Products.Common;

namespace Gulafshan.Application.Features.Products.Commands.UpdateProduct;

internal sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Mahsulot nomi bo'sh bo'lishi mumkin emas.")
            .MaximumLength(256).WithMessage("Mahsulot nomi 256 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug bo'sh bo'lishi mumkin emas.")
            .MaximumLength(150).WithMessage("Slug 150 ta belgidan oshmasligi kerak.")
            .Matches(ValidationPatterns.Slug)
            .WithMessage("Slug faqat kichik lotin harflar, raqamlar va defisdan iborat bo'lishi kerak.");

        RuleFor(x => x.ShortDescription)
            .NotEmpty().WithMessage("Qisqacha tavsif bo'sh bo'lishi mumkin emas.")
            .MaximumLength(500).WithMessage("Qisqacha tavsif 500 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Tavsif bo'sh bo'lishi mumkin emas.")
            .MaximumLength(10000).WithMessage("Tavsif 10000 ta belgidan oshmasligi kerak.");

        RuleFor(x => x.Pricing)
            .NotNull().WithMessage("Narx ma'lumotlari ko'rsatilishi shart.")
            .SetValidator(new ProductPricingDataValidator());

        // `!` xavfsiz: When sharti tufayli validator faqat CareGuide null bo'lmaganda ishlaydi
        RuleFor(x => x.CareGuide!)
            .SetValidator(new CareGuideDataValidator())
            .When(x => x.CareGuide is not null);
    }
}
