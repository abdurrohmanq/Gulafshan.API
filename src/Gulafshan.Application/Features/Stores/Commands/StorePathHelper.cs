namespace Gulafshan.Application.Features.Stores.Commands;

/// <summary>Public storage URL'idan ichki path'ni ajratadi (o'chirish uchun). `/{bucket}/{path}` → `{path}`.</summary>
internal static class StorePathHelper
{
    public static string? ExtractPath(string? url)
    {
        if (string.IsNullOrEmpty(url))
            return null;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return null;

        var segments = uri.AbsolutePath.TrimStart('/').Split('/', 2);
        return segments.Length == 2 ? segments[1] : null;
    }
}
