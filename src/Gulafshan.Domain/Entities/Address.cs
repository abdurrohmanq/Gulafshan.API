using Gulafshan.Domain.Entities.Commons;
using Gulafshan.Domain.Enums;
using NetTopologySuite.Geometries;

namespace Gulafshan.Domain.Entities
{
    public sealed class Address : AuditableEntity
    {
        private Address() { }
        public Guid OwnerId { get; private set; }
        public AddressOwnerType OwnerType { get; private set; }
        public string Label { get; private set; } = string.Empty;

        public string District { get; private set; } = string.Empty;
        public string Street { get; private set; } = string.Empty;
        public string HouseNumber { get; private set; } = string.Empty;

        public string? Entrance { get; private set; }
        public string? Floor { get; private set; }
        public string? Flat { get; private set; }
        public string? Doorphone { get; private set; }

        public string? ReferencePoint { get; private set; }
        public Guid CityId { get; set; }
        public City City { get; set; } = null!;

        // Geolokatsiya
        public Point? Location { get; private set; }

        public bool IsDefault { get; private set; }
        public string CityName => City?.Name ?? string.Empty;
        public string RegionName => City?.Region?.Name ?? string.Empty;

        // Factory method
        public static Address Create(
            Guid ownerId,
            AddressOwnerType ownerType,
            string label,
            Guid cityId,
            string district,
            string street,
            string houseNumber,
            string? entrance = null,
            string? floor = null,
            string? flat = null,
            string? doorphone = null,
            string? referencePoint = null,
            double? latitude = null,
            double? longitude = null)
        {
            return new Address
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                OwnerType = ownerType,
                Label = label,
                CityId = cityId,
                District = district,
                Street = street,
                HouseNumber = houseNumber,
                Entrance = entrance,
                Floor = floor,
                Flat = flat,
                Doorphone = doorphone,
                ReferencePoint = referencePoint,
                IsDefault = false,
                Location = latitude.HasValue && longitude.HasValue
                ? new Point(longitude.Value, latitude.Value)
                { SRID = 4326 } // WGS84 standart
                : null
            };
        }

        public void Update(
            string label,
            Guid cityId,
            string district,
            string street,
            string houseNumber,
            string? entrance,
            string? floor,
            string? flat,
            string? doorphone,
            string? referencePoint,
            double? latitude,
            double? longitude)
        {
            Label = label;
            CityId = cityId;
            District = district;
            Street = street;
            HouseNumber = houseNumber;
            Entrance = entrance;
            Floor = floor;
            Flat = flat;
            Doorphone = doorphone;
            ReferencePoint = referencePoint;
            Location = latitude.HasValue && longitude.HasValue
                ? new Point(longitude.Value, latitude.Value) { SRID = 4326 }
                : null;
        }

        public void SetAsDefault() => IsDefault = true;
        public void RemoveDefault() => IsDefault = false;

        // To'liq manzilni bitta string sifatida olish
        public string GetFullAddress()
        {
            var parts = new List<string> { City.Name, District, Street, HouseNumber };

            if (!string.IsNullOrEmpty(Flat))
                parts.Add($"kv. {Flat}");

            return string.Join(", ", parts.Where(p => !string.IsNullOrEmpty(p)));
        }
    }
}
