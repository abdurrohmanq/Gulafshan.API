using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.RejectReview;

public sealed record RejectReviewCommand(Guid ReviewId) : IRequest<ErrorOr<Updated>>;
