using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Commands.UpdateBanner;

/// <summary>Banner tahriri: maqsad kategoriya, sarlavha, faollik va tartib.</summary>
public sealed record UpdateBannerCommand(
    Guid Id,
    Guid CategoryId,
    string? Title,
    bool IsActive,
    int SortOrder) : IRequest<ErrorOr<Updated>>;
