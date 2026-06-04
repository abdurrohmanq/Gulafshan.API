namespace Gulafshan.Domain.Entities.Commons
{
    public interface ILocalizableEntity
    {
        string Name { get; set; }
        string NameRu { get; set; }
        string? NameEn { get; set; }
        string? NameKa { get; set; }
    }
}
