namespace Gulafshan.Domain.Entities.Commons
{
    public abstract class AuditableEntity : Entity, IAuditableEntity, IDeletableEntity
    {
        public bool IsDeleted { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
