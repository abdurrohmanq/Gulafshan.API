using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.SendInquiryMessage;

/// <summary>Mavjud suhbatga xabar qo'shadi (mijoz egasi yoki do'kon selleri).</summary>
public sealed record SendInquiryMessageCommand(
    Guid InquiryId,
    string Content) : IRequest<ErrorOr<Guid>>;
