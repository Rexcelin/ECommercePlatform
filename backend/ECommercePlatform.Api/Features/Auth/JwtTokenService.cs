using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommercePlatform.Api.Features.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommercePlatform.Api.Features.Auth;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public IssuedJwtToken CreateToken(User user)
    {
        if (!_settings.IsValid())
        {
            throw new InvalidOperationException("JWT configuration is missing or invalid.");
        }

        if (user.Role is not (UserRoles.Admin or UserRoles.Customer))
        {
            throw new InvalidOperationException("The user has an unsupported role.");
        }

        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_settings.AccessTokenMinutes);
        var claims = new[]
        {
            new Claim("sub", user.UserId.ToString()),
            new Claim("name", user.Name),
            new Claim("email", user.Email),
            new Claim("role", user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _settings.Issuer,
            _settings.Audience,
            claims,
            now,
            expiresAt,
            credentials);

        return new IssuedJwtToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
