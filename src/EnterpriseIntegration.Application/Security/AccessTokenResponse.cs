namespace EnterpriseIntegration.Application.Security;

public sealed record AccessTokenResponse(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt,
    string[] Roles);
