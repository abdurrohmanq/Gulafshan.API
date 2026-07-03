using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public class Store : AuditableEntity
    {
        private Store() { }

        /// <summary>
        /// Do'kon nomi
        /// </summary>
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        /// <summary>
        /// URL uchun unikal identifikator, masalan: "my-store"
        /// </summary>
        public string Slug { get; private set; } = string.Empty;
        public Guid AddressId { get; private set; }
        public Address Address { get; private set; } = null!;

        /// <summary>
        /// Asosiy telefon raqami
        /// </summary>
        public string PhoneNumber { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }

        /// <summary>
        /// Elektron pochta
        /// </summary>
        public string? Email { get; private set; }

        /// <summary>
        /// Biz haqimizda (HTML Editor)
        /// </summary>
        public string? About { get; private set; }

        public ICollection<Seller> Sellers { get; private set; } = [];
        public StoreLogo? Logo { get; private set; }

        /// <summary>Do'kon sahifasi orqa fon (cover/banner) rasmi — to'liq public URL. Sotuvchi o'rnatadi.</summary>
        public string? CoverImageUrl { get; private set; }

        public static Store Create(
            string name,
            string description,
            string slug,
            string phoneNumber,
            string? email,
            string? about)
            => new()
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                Slug = slug,
                PhoneNumber = phoneNumber,
                Email = email,
                About = about,
                // Admin sotuvchi arizasini tasdiqlamaguncha do'kon faol emas.
                IsActive = false
            };

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;

        public void Update(
            string name,
            string description,
            string slug,
            string phoneNumber,
            string? email,
            string? about)
        {
            Name = name;
            Description = description;
            Slug = slug;
            PhoneNumber = phoneNumber;
            Email = email;
            About = about;
        }

        public void SetAddress(Guid addressId) => AddressId = addressId;

        public void SetCoverImage(string url) => CoverImageUrl = url;
        public void ClearCoverImage() => CoverImageUrl = null;
    }
}
