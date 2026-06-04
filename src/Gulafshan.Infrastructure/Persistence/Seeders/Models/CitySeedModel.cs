using System.Text.Json.Serialization;

namespace Gulafshan.Infrastructure.Persistence.Seeders.Models;

internal sealed class CitySeedModel
{
    [JsonPropertyName("areaid")]
    public string AreaId { get; set; } = string.Empty;

    [JsonPropertyName("regionid")]
    public string RegionId { get; set; } = string.Empty;

    [JsonPropertyName("areacode")]
    public string AreaCode { get; set; } = string.Empty;

    [JsonPropertyName("nameRu")]
    public string NameRu { get; set; } = string.Empty;

    [JsonPropertyName("nameUz")]
    public string NameUz { get; set; } = string.Empty;

    [JsonPropertyName("isdeleted")]
    public int IsDeleted { get; set; }
}
