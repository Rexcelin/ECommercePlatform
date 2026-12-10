namespace ECommercePlatform.Api.Features.Carts;

public enum CartError
{
    None,
    Invalid,
    ProductNotFound,
    ItemNotFound,
    Unavailable,
    InsufficientStock,
    Persistence
}

public sealed record CartResult<T>(T? Value, CartError Error)
{
    public bool Succeeded => Error == CartError.None;

    public static CartResult<T> Success(T value) => new(value, CartError.None);

    public static CartResult<T> Failure(CartError error) => new(default, error);
}
