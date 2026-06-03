using Gulafshan.Domain.Entities.Commons;
using System.Reflection;

namespace Gulafshan.Domain.Entities
{
    public class Customer : AuditableEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public Guid? AddressId { get; set; }
        public Address? Address { get; set; }
    }
}
