namespace Gulafshan.Infrastructure.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    // Base URL of the Identity service — used for OIDC discovery and issuer validation.
    // JWT Bearer middleware fetches /.well-known/openid-configuration automatically,
    // then pulls the RSA public key from jwks_uri. No shared secret required.
    public string Authority { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    // Set to false in development when Identity service runs on HTTP or self-signed cert.
    public bool RequireHttpsMetadata { get; init; } = true;
}
