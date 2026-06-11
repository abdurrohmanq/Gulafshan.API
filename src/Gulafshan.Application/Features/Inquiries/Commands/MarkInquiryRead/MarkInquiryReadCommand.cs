using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.MarkInquiryRead;

/// <summary>Suhbatdagi boshqa tomonning xabarlarini o'qilgan deb belgilaydi.</summary>
public sealed record MarkInquiryReadCommand(Guid InquiryId) : IRequest<ErrorOr<Updated>>;
