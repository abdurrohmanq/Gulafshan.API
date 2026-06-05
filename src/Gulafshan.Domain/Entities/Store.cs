using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public class Store : AuditableEntity
    {
        /// <summary>
        /// Название магазина
        /// </summary>
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Уникальный идентификатор для URL, например: "my-store"
        /// </summary>
        public string Slug { get; set; } = string.Empty;
        public Guid AddressId { get; set; }
        public Address Address { get; set; } = null!;

        /// <summary>
        /// Номер телефона основной
        /// </summary>
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        /// <summary>
        /// Электрон почта
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// О нас (HTML Editor)
        /// </summary>
        public string? About { get; set; }

        public ICollection<Seller> Sellers { get; set; } = null!;
        public StoreLogo? Logo { get; set; }
    }
}
