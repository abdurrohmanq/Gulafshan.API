using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Addresses.Commands.SetDefaultAddress;

/// <summary>Bitta manzilni asosiy (default) qiladi, boshqalardan default'ni olib tashlaydi.</summary>
public sealed record SetDefaultAddressCommand(Guid Id) : IRequest<ErrorOr<Updated>>;
