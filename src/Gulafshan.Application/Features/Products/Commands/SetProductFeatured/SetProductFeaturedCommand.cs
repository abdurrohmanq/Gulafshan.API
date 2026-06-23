using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.SetProductFeatured;

/// <summary>
/// Mahsulotni "tavsiya etilamiz" (featured) deb belgilaydi yoki belgini olib tashlaydi.
/// Faqat admin — bu platforma qarori, sotuvchi emas.
/// </summary>
public sealed record SetProductFeaturedCommand(Guid Id, bool IsFeatured) : IRequest<ErrorOr<Updated>>;
