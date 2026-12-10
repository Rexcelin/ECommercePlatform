namespace ECommercePlatform.Api.Features.Orders;

public enum OrderError
{
    None,
    Invalid,
    CartEmpty,
    NotFound,
    Conflict,
    ProductUnavailable,
    InsufficientStock,
    TotalLimitExceeded,
    Persistence
}

public sealed record OrderResult<T>(T? Value, OrderError Error)
{
    public bool Succeeded => Error == OrderError.None;

    public static OrderResult<T> Success(T value) => new(value, OrderError.None);

    public static OrderResult<T> Failure(OrderError error) => new(default, error);
}
