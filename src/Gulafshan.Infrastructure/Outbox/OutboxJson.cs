using System.Text.Json;

namespace Gulafshan.Infrastructure.Outbox;

/// <summary>
/// Outbox payload'i uchun yagona serializer — yozish (interceptor) va o'qish (processor)
/// bir xil sozlamadan foydalanadi.
/// </summary>
internal static class OutboxJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
