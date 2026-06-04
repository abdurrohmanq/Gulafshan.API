using System.Text.Json.Serialization;

namespace Gulafshan.Infrastructure.Persistence.Seeders.Models;

internal sealed class RegionSeedModel
{
    [JsonPropertyName("regionid")]
    public string RegionId { get; set; } = string.Empty;

    [JsonPropertyName("regioncode")]
    public string RegionCode { get; set; } = string.Empty;

    [JsonPropertyName("regioncode2")]
    public string RegionCode2 { get; set; } = string.Empty;

    [JsonPropertyName("nameRu")]
    public string NameRu { get; set; } = string.Empty;

    [JsonPropertyName("nameUz")]
    public string NameUz { get; set; } = string.Empty;

    [JsonPropertyName("isdeleted")]
    public int IsDeleted { get; set; }
}
