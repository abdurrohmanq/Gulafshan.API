using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.ApproveReview;

public sealed record ApproveReviewCommand(Guid ReviewId) : IRequest<ErrorOr<Updated>>;
