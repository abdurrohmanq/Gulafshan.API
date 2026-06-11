using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Reviews.Commands.CreateReview;

/// <summary>Yetkazilgan buyurtma elementi uchun sharh qoldiradi (verified purchase).</summary>
public sealed record CreateReviewCommand(
    Guid OrderItemId,
    int Rating,
    string? Comment) : IRequest<ErrorOr<Guid>>;
