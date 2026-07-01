using EnterpriseIntegration.Application.Security;

namespace EnterpriseIntegration.Application.Abstractions;

public interface IAccessTokenService
{
    AccessTokenResponse CreateToken(LoginRequest request);
}
