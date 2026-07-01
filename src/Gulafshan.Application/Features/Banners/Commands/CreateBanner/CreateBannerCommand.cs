using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Commands.CreateBanner;

/// <summary>Yangi banner (rasm keyin alohida yuklanadi). Nofaol holatda yaratiladi.</summary>
public sealed record CreateBannerCommand(Guid CategoryId, string? Title) : IRequest<ErrorOr<Guid>>;
