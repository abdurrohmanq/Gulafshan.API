namespace Gulafshan.Domain.Entities.Commons
{
    /// <summary>
    /// Базовый класс для сущностей поддерживающих локализацию и аудит 
    /// </summary>
    public abstract class LocalizableAuditableEntity : Entity, ILocalizableEntity, IAuditableEntity
    {
        /// <summary>
        /// Наименование на узбекском объязательно для заполнение
        /// </summary>
        public string Name { get; set; } = default!;

        /// <summary>
        /// Наименование на русском обязательно для заполненние
        /// </summary>
        public string NameRu { get; set; } = default!;

        /// <summary>
        /// Наименование на английском
        /// </summary>
        public string? NameEn { get; set; }

        /// <summary>
        /// Наименование на каракалпакском
        /// </summary>
        public string? NameKa { get; set; }
        public bool IsDeleted { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
