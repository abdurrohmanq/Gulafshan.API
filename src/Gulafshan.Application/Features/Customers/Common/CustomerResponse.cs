namespace Gulafshan.Application.Features.Customers.Common;

public sealed record CustomerResponse(
    Guid Id,
    Guid UserId,
    string FirstName,
    string LastName,
    string? MiddleName,
    DateTimeOffset CreatedAt);
