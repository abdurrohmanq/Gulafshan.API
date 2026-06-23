using ErrorOr;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Commands.CreateCustomerAddress;

/// <summary>
/// Joriy mijoz uchun yetkazib berish manzili yaratadi. Birinchi manzil avtomatik
/// default bo'ladi. Customer profili oldindan mavjud bo'lishi shart.
/// </summary>
public sealed record CreateCustomerAddressCommand(
    Guid CityId,
    string District,
    string Street,
    string HouseNumber,
    string? ReferencePoint,
    string? Label) : IRequest<ErrorOr<Guid>>;
