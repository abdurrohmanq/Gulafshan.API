using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Gulafshan.Domain.Events;

namespace Gulafshan.Domain.Entities.Commons
{
    public abstract class Entity : IEntity
    {
        [Key]
        public Guid Id { get; set; }

        private readonly List<IDomainEvent> _domainEvents = [];

        /// <summary>
        /// Bu entity'da to'plangan, hali outbox'ga yozilmagan domain hodisalari.
        /// EF tomonidan jadvalga map qilinmaydi.
        /// </summary>
        [NotMapped]
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void RaiseDomainEvent(IDomainEvent domainEvent)
            => _domainEvents.Add(domainEvent);

        public void ClearDomainEvents()
            => _domainEvents.Clear();
    }
}
