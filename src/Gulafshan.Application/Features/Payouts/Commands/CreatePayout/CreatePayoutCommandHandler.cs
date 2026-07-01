using ErrorOr;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Core.WorkContexts;
using Gulafshan.Domain.Entities;
using Gulafshan.Domain.Enums;
using Gulafshan.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Gulafshan.Application.Features.Payouts.Commands.CreatePayout;

internal sealed class CreatePayoutCommandHandler(
    IApplicationDbContext db,
    IWorkContext workContext)
    : IRequestHandler<CreatePayoutCommand, ErrorOr<Guid>>
{
    public async Task<ErrorOr<Guid>> Handle(
        CreatePayoutCommand request,
        CancellationToken cancellationToken)
    {
        if (!workContext.IsAdmin)
            return DomainErrors.Auth.AdminRequired;

        var seller = await db.Sellers
            .Where(s => s.Id == request.SellerId)
            .Select(s => new { s.BankCardNumber, s.BankCardHolderName })
            .FirstOrDefaultAsync(cancellationToken);

        if (seller is null)
            return DomainErrors.Seller.NotFound;

        if (string.IsNullOrWhiteSpace(seller.BankCardNumber) || string.IsNullOrWhiteSpace(seller.BankCardHolderName))
            return DomainErrors.Payout.NoBankCard;

        // Faqat Available (hold tugagan, refund oynasi yopiq) daromadlar — tracked (status PaidOut ga o'zgaradi).
        var earnings = await db.SellerEarnings
            .Where(e => e.SellerId == request.SellerId && e.Status == EarningStatus.Available)
            .ToListAsync(cancellationToken);

        if (earnings.Count == 0)
            return DomainErrors.Payout.NoAvailableEarnings;

        var payout = Payout.Create(request.SellerId, earnings, seller.BankCardNumber, seller.BankCardHolderName);
        db.Payouts.Add(payout);

        await db.SaveChangesAsync(cancellationToken);

        return payout.Id;
    }
}
