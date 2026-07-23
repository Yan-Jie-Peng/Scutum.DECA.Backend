namespace Scutum.IIoT.Events
{
    /// <summary>
    /// Tag 变更发布抽象。由宿主注入实现；IIoT 采集侧只调用，不依赖业务。
    /// </summary>
    public interface ITagChangePublisher
    {
        void Publish(IReadOnlyList<TagChangedEvent> changes);
    }
}
