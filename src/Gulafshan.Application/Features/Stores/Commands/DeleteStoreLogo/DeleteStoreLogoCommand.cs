using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Stores.Commands.DeleteStoreLogo;

public sealed record DeleteStoreLogoCommand : IRequest<ErrorOr<Success>>;
