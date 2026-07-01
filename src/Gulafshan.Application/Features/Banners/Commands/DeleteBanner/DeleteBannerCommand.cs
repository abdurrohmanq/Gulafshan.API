using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Banners.Commands.DeleteBanner;

public sealed record DeleteBannerCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
