namespace Scutum.AdapterDb.Handlers;

public interface IAdapterInboundHandler
{
    string TableName { get; }
    Task ProcessPendingAsync(CancellationToken cancellationToken);
}
