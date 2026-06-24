using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Addresses.Commands.DeleteAddress;

/// <summary>Manzilni soft-delete qiladi (faqat egasi — joriy mijoz).</summary>
public sealed record DeleteAddressCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
