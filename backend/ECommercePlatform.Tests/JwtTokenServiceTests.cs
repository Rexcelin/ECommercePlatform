using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommercePlatform.Api.Features.Auth;
using ECommercePlatform.Api.Features.Users;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommercePlatform.Tests;

public class JwtTokenServiceTests
{
    private static JwtSettings CreateSettings() => new()
    {
        Issuer = "test-issuer",
        Audience = "test-audience",
        SigningKey = "test-signing-key-with-at-least-thirty-two-bytes",
        AccessTokenMinutes = 15
    };

    [Fact]
    public void CreateToken_ProducesValidSignedTokenWithRoleAndExpiry()
    {
        var settings = CreateSettings();
        var service = new JwtTokenService(Options.Create(settings));
        var user = new User
        {
            UserId = 12,
            Name = "Customer",
            Email = "customer@example.com",
            Role = UserRoles.Customer,
            IsActive = true
        };

        var issued = service.CreateToken(user);
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(
            issued.AccessToken,
            settings.CreateTokenValidationParameters(),
            out var validatedToken);

        Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.Equal("12", principal.FindFirst("sub")?.Value);
        Assert.Equal("Customer", principal.Identity?.Name);
        Assert.True(principal.IsInRole(UserRoles.Customer));
        Assert.InRange(issued.ExpiresAtUtc, DateTime.UtcNow.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
    }

    [Fact]
    public void ValidateToken_RejectsWrongAudience()
    {
        var settings = CreateSettings();
        var service = new JwtTokenService(Options.Create(settings));
        var token = service.CreateToken(new User
        {
            UserId = 1,
            Name = "Admin",
            Email = "admin@example.com",
            Role = UserRoles.Admin
        });
        var validationParameters = settings.CreateTokenValidationParameters();
        validationParameters.ValidAudience = "wrong-audience";

        Assert.Throws<SecurityTokenInvalidAudienceException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(token.AccessToken, validationParameters, out _));
    }

    [Fact]
    public void ValidateToken_RejectsExpiredToken()
    {
        var settings = CreateSettings();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = DateTime.UtcNow;
        var expiredToken = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            new[] { new Claim("sub", "1"), new Claim("role", UserRoles.Customer) },
            now.AddMinutes(-10),
            now.AddMinutes(-2),
            credentials);
        var serializedToken = new JwtSecurityTokenHandler().WriteToken(expiredToken);

        Assert.Throws<SecurityTokenExpiredException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(
                serializedToken,
                settings.CreateTokenValidationParameters(),
                out _));
    }

    [Fact]
    public void CreateToken_RejectsUnsupportedRole()
    {
        var service = new JwtTokenService(Options.Create(CreateSettings()));

        Assert.Throws<InvalidOperationException>(() => service.CreateToken(new User { Role = "SuperUser" }));
    }
}
