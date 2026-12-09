namespace ECommercePlatform.Api.Features.Shared;

public enum OperationError
{
    None,
    Invalid,
    NotFound,
    Conflict,
    Persistence
}

public sealed record OperationResult<T>(T? Value, OperationError Error)
{
    public bool Succeeded => Error == OperationError.None;

    public static OperationResult<T> Success(T value) => new(value, OperationError.None);

    public static OperationResult<T> Failure(OperationError error) => new(default, error);
}
