using ErrorOr;
using Gulafshan.Application.Common.Constants;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Refunds.Commands.UploadRefundMedia;

internal sealed class UploadRefundMediaCommandHandler(
    IApplicationDbContext db,
    ICustomerContext customerContext,
    IStorageService storage)
    : IRequestHandler<UploadRefundMediaCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        UploadRefundMediaCommand request,
        CancellationToken cancellationToken)
    {
        var customerId = await customerContext.GetCustomerIdAsync(cancellationToken);
        if (customerId is null)
            return DomainErrors.Auth.CustomerRequired;

        var refund = await db.RefundRequests
            .Include(r => r.Media)
            .FirstOrDefaultAsync(r => r.Id == request.RefundRequestId, cancellationToken);

        if (refund is null)
            return DomainErrors.Refund.NotFound;

        if (refund.CustomerId != customerId.Value)
            return DomainErrors.Refund.Forbidden;

        if (refund.Status != RefundStatus.Pending)
            return DomainErrors.Refund.AlreadyReviewed;

        // Faqat qo'llab-quvvatlanadigan rasm formatlari (aks holda SkiaSharp o'qiy olmay 500 beradi — masalan HEIC).
        if (!MediaLimits.IsImage(request.ContentType))
            return DomainErrors.Media.UnsupportedType;
        if (request.FileSize > MediaLimits.MaxImageSizeBytes)
            return DomainErrors.Media.FileTooLarge;

        var uploaded = await storage.UploadImageAsync(
            request.FileStream, request.FileName, "refunds", cancellationToken);

        var media = refund.AddMedia(uploaded.OriginalPath, uploaded.ThumbnailPath);
        await db.SaveChangesAsync(cancellationToken);

        return media.Id;
    }
}
