using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Sellers.Common;

public sealed record SellerResponse(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string? MiddleName,
    string Phone,
    string? TelegramUsername,
    string? AvatarUrl,
    SellerStatus Status,
    Guid StoreId,
    DateTimeOffset CreatedAt);
