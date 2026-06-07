namespace Gulafshan.Application.Features.Customers.Queries.Models;

public sealed record CustomerModel
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? MiddleName { get; init; }
    public Guid? AddressId { get; init; }
}
