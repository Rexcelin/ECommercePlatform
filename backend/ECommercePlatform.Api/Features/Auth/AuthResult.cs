namespace ECommercePlatform.Api.Features.Auth;

public enum AuthError
{
    None,
    InvalidRequest,
    Conflict,
    Unauthorized,
    Persistence
}

public sealed record AuthResult<T>(T? Value, AuthError Error)
{
    public bool Succeeded => Error == AuthError.None;

    public static AuthResult<T> Success(T value) => new(value, AuthError.None);

    public static AuthResult<T> Failure(AuthError error) => new(default, error);
}
