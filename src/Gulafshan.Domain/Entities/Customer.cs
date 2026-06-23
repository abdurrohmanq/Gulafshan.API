using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities;

public sealed class Customer : AuditableEntity
{
    private Customer() { }

    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? MiddleName { get; private set; }
    public Guid? AddressId { get; private set; }
    public Address? Address { get; private set; }

    public static Customer Create(Guid userId, string firstName, string lastName, string? middleName = null)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            MiddleName = middleName
        };

    public void Update(string firstName, string lastName, string? middleName)
    {
        FirstName = firstName;
        LastName = lastName;
        MiddleName = middleName;
    }

    /// <summary>Asosiy (default) yetkazib berish manzilini o'rnatadi.</summary>
    public void SetAddress(Guid addressId) => AddressId = addressId;
}
