using Gulafshan.Domain.Entities.Commons;

namespace Gulafshan.Domain.Entities
{
    public class City : AuditableEntity
    {
        public Guid RegionId { get; set; }
        public Region Region { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string NameRu { get; set; } = string.Empty;
        public string? NameKa { get; set; }
        /// <summary>
        /// Код СОАТО
        /// </summary>
        public string Code { get; set; } = string.Empty;
    }
}
