using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.DeleteReview;

public sealed record DeleteReviewCommand(Guid ReviewId) : IRequest<ErrorOr<Deleted>>;
