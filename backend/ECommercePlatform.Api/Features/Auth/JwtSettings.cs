using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ECommercePlatform.Api.Features.Auth;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; }

    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Issuer) &&
            !string.IsNullOrWhiteSpace(Audience) &&
            Encoding.UTF8.GetByteCount(SigningKey) >= 32 &&
            AccessTokenMinutes is > 0 and <= 120;
    }

    public TokenValidationParameters CreateTokenValidationParameters()
    {
        if (!IsValid())
        {
            throw new InvalidOperationException("JWT configuration is missing or invalid.");
        }

        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    }
}
