using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Refunds.Commands.UploadRefundMedia;

/// <summary>Refund so'roviga isbot rasm biriktiradi (bittalab, review media naqshi bilan).</summary>
public sealed record UploadRefundMediaCommand(
    Guid RefundRequestId,
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<ErrorOr<Guid>>;
