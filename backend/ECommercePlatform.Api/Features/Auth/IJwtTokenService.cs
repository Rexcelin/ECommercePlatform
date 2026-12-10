using ECommercePlatform.Api.Features.Users;

namespace ECommercePlatform.Api.Features.Auth;

public interface IJwtTokenService
{
    IssuedJwtToken CreateToken(User user);
}

public sealed record IssuedJwtToken(string AccessToken, DateTime ExpiresAtUtc);
