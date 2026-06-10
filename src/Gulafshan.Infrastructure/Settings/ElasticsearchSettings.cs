namespace Gulafshan.Infrastructure.Settings;

public sealed class ElasticsearchSettings
{
    public const string SectionName = "Elasticsearch";

    public string Uri { get; init; } = "http://localhost:9200";

    /// <summary>Yozish uchun aniq index nomi (versiyalangan).</summary>
    public string ProductsIndex { get; init; } = "products_v1";

    /// <summary>O'qish uchun alias — zero-downtime reindex'da yangi indexga ko'chiriladi.</summary>
    public string ProductsAlias { get; init; } = "products";

    public string? Username { get; init; }
    public string? Password { get; init; }
}
