using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnterpriseIntegration.Application.Abstractions;
using EnterpriseIntegration.Application.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EnterpriseIntegration.Infrastructure.Authentication;

public sealed class JwtAccessTokenService : IAccessTokenService
{
    private readonly DemoUserOptions _demoUserOptions;
    private readonly JwtOptions _jwtOptions;

    public JwtAccessTokenService(IOptions<DemoUserOptions> demoUserOptions, IOptions<JwtOptions> jwtOptions)
    {
        _demoUserOptions = demoUserOptions.Value;
        _jwtOptions = jwtOptions.Value;
    }

    public AccessTokenResponse CreateToken(LoginRequest request)
    {
        if (!IsValidUser(request))
        {
            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, request.Username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new(ClaimTypes.Name, request.Username)
        };

        claims.AddRange(_demoUserOptions.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AccessTokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            "Bearer",
            expiresAt,
            _demoUserOptions.Roles);
    }

    private bool IsValidUser(LoginRequest request)
    {
        return string.Equals(request.Username, _demoUserOptions.Username, StringComparison.Ordinal)
            && string.Equals(request.Password, _demoUserOptions.Password, StringComparison.Ordinal);
    }
}
