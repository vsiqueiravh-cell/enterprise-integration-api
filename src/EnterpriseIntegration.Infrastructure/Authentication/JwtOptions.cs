namespace EnterpriseIntegration.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "enterprise-integration-api";
    public string Audience { get; init; } = "enterprise-integrations";
    public string SigningKey { get; init; } = "local-development-signing-key-change-before-production";
    public int ExpirationMinutes { get; init; } = 60;
}
