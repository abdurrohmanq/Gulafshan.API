using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.UpdateReview;

public sealed record UpdateReviewCommand(
    Guid ReviewId,
    int Rating,
    string? Comment) : IRequest<ErrorOr<Updated>>;
