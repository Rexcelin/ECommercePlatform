namespace ECommercePlatform.Api.Features.Orders;

public interface IOrderTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
}
