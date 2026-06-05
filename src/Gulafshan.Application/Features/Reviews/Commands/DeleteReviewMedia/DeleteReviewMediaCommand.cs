using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.DeleteReviewMedia;

public sealed record DeleteReviewMediaCommand(Guid ReviewId, Guid MediaId) : IRequest<ErrorOr<Deleted>>;
