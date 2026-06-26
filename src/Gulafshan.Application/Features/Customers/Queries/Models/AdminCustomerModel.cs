namespace Gulafshan.Application.Features.Customers.Queries.Models;

/// <summary>Admin xaridorlar ro'yxatidagi qator — buyurtmalar soni va qo'shilgan sana bilan.</summary>
public sealed record AdminCustomerModel
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? MiddleName { get; init; }
    public int OrderCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
