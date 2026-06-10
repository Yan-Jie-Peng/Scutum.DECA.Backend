namespace Scutum.AdapterDb.Handlers;

public interface IAdapterOutboundHandler
{
    string TableName { get; }
    Task ProducePendingAsync(CancellationToken cancellationToken);
    Task PollResultsAsync(CancellationToken cancellationToken);
    Task RetryFailedAsync(CancellationToken cancellationToken);
}
