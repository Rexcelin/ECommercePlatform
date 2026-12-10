namespace ECommercePlatform.Api.Features.Auth;

public interface IAuthService
{
    Task<AuthResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);

    Task<AuthResult<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
