using System.Text.Json;

namespace Gulafshan.Infrastructure.Search;

/// <summary>
/// Elasticsearch bilan barcha JSON almashinuvi uchun yagona serializer sozlamasi.
/// Yozish (index) va o'qish (search _source) bir xil camelCase qoidasidan foydalanadi —
/// maydon nomlari kafolatlangan holda mos keladi.
/// </summary>
internal static class ElasticJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
}
