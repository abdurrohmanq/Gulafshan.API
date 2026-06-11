using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Products.Commands.SetVariantActive;

/// <summary>Variantni sotuvga qo'yadi yoki sotuvdan oladi (IsActive).</summary>
public sealed record SetVariantActiveCommand(
    Guid VariantId,
    bool IsActive) : IRequest<ErrorOr<Updated>>;
