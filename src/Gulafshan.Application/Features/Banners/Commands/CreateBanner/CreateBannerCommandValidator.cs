using FluentValidation;

namespace Gulafshan.Application.Features.Banners.Commands.CreateBanner;

public sealed class CreateBannerCommandValidator : AbstractValidator<CreateBannerCommand>
{
    public CreateBannerCommandValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Title).MaximumLength(200);
    }
}
