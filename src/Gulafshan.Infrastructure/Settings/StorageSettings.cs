namespace Gulafshan.Infrastructure.Settings;

public sealed class StorageSettings
{
    public const string SectionName = "Storage";

    public string Endpoint { get; init; } = "localhost:9000";
    public string AccessKey { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
    public string BucketName { get; init; } = "gulafshan-media";
    public string PublicEndpoint { get; init; } = string.Empty;
    public bool UseSSL { get; init; } = false;
}
