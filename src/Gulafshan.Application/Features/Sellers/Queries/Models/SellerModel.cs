using Gulafshan.Domain.Enums;

namespace Gulafshan.Application.Features.Sellers.Queries.Models;

public sealed record SellerModel
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }

    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? MiddleName { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public Gender? Gender { get; init; }
    public string? AvatarUrl { get; init; }

    public string Phone { get; init; } = string.Empty;
    public string? SecondaryPhone { get; init; }
    public string? TelegramUsername { get; init; }

    public string? PassportSeries { get; init; }
    public string? PassportNumber { get; init; }
    public string? Pinfl { get; init; }

    public string? BankName { get; init; }
    public string? BankCardNumber { get; init; }
    public string? BankCardHolderName { get; init; }

    public SellerStatus Status { get; init; }
    public string? RejectionReason { get; init; }

    public Guid StoreId { get; init; }
    public string StoreName { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
}
