namespace Scutum.IIoT.Events
{
    /// <summary>
    /// Tag 变更业务处理。实现放在 Service/Api，由消费 HostedService 调用。
    /// </summary>
    public interface ITagChangeHandler
    {
        Task HandleAsync(IReadOnlyList<TagChangedEvent> changes, CancellationToken ct);
    }
}
