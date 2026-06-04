using System.ComponentModel.DataAnnotations;

namespace Gulafshan.Domain.Entities.Commons
{
    public abstract class Entity : IEntity
    {
        [Key]
        public Guid Id { get; set; }
    }
}
