using System.Collections.Generic;
using System.Threading.Channels;
using Scutum.IIoT.Events;

namespace Scutum.Api.TagChange
{
    /// <summary>
    /// 进程内异步队列发布：Publish 立即入队，不阻塞采集线程。
    /// </summary>
    public sealed class TagChangePublisher : ITagChangePublisher
    {
        private readonly Channel<IReadOnlyList<TagChangedEvent>> _channel =
            Channel.CreateUnbounded<IReadOnlyList<TagChangedEvent>>(new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            });

        public ChannelReader<IReadOnlyList<TagChangedEvent>> Reader => _channel.Reader;

        public void Publish(IReadOnlyList<TagChangedEvent> changes)
        {
            if (changes == null || changes.Count == 0)
                return;

            _channel.Writer.TryWrite(changes);
        }
    }
}
