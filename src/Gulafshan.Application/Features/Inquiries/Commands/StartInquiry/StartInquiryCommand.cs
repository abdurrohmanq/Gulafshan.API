using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Inquiries.Commands.StartInquiry;

/// <summary>Mahsulot bo'yicha yangi savol-javob suhbatini boshlaydi (mijoz).</summary>
public sealed record StartInquiryCommand(
    Guid ProductId,
    string Content) : IRequest<ErrorOr<Guid>>;
