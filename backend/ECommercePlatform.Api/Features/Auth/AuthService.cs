using System.ComponentModel.DataAnnotations;
using ECommercePlatform.Api.Features.Shared;
using ECommercePlatform.Api.Features.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Api.Features.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _tokens;
    private readonly User _dummyUser = new();
    private readonly string _dummyPasswordHash;

    public AuthService(
        IUserRepository users,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService tokens)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
        _dummyPasswordHash = _passwordHasher.HashPassword(_dummyUser, Guid.NewGuid().ToString("N"));
    }

    public async Task<AuthResult<AuthResponseDto>> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 100 ||
            !IsValidEmail(request.Email) || !IsValidPassword(request.Password))
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.InvalidRequest);
        }

        var email = request.Email.Trim();
        var normalizedEmail = NormalizeEmail(email);
        if (await _users.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken) is not null)
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.Conflict);
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            NormalizedEmail = normalizedEmail,
            Role = UserRoles.Customer,
            IsActive = true
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        try
        {
            await _users.AddAsync(user, cancellationToken);
        }
        catch (DbUpdateException exception) when (SqlServerErrorHelper.IsUniqueConstraintViolation(exception))
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.Conflict);
        }
        catch (DbUpdateException)
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.Persistence);
        }

        return AuthResult<AuthResponseDto>.Success(CreateResponse(user));
    }

    public async Task<AuthResult<AuthResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidEmail(request.Email) || !IsValidPassword(request.Password))
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.InvalidRequest);
        }

        var user = await _users.GetByNormalizedEmailAsync(NormalizeEmail(request.Email), cancellationToken);
        if (user is null || !user.IsActive)
        {
            _passwordHasher.VerifyHashedPassword(_dummyUser, _dummyPasswordHash, request.Password);
            return AuthResult<AuthResponseDto>.Failure(AuthError.Unauthorized);
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification is not (PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded))
        {
            return AuthResult<AuthResponseDto>.Failure(AuthError.Unauthorized);
        }

        return AuthResult<AuthResponseDto>.Success(CreateResponse(user));
    }

    private AuthResponseDto CreateResponse(User user)
    {
        var token = _tokens.CreateToken(user);
        return new AuthResponseDto(
            token.AccessToken,
            token.ExpiresAtUtc,
            new AuthenticatedUserDto(user.UserId, user.Name, user.Email, user.Role));
    }

    private static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Trim().Length <= 254 &&
            new EmailAddressAttribute().IsValid(email.Trim());
    }

    private static bool IsValidPassword(string password)
    {
        return !string.IsNullOrEmpty(password) && password.Length is >= 8 and <= 128;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();
}
