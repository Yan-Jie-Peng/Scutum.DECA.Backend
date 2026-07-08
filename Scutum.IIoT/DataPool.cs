using System.Collections.Concurrent;
using Scutum.IIoT.NorthboundInterface;

namespace Scutum.IIoT
{
    public class DataPool
    {
        public static readonly object LockObject = new object();
        private static DataPool? _Instance = null;
        public static DataPool Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new DataPool();
                return _Instance;
            }
        }

        /// <summary>
        /// 缓冲读取到Tag值队列
        /// </summary>
        public ConcurrentQueue<Data.Dtos.TagDto> BufferTagQueue { get; set; }

        /// <summary>
        /// 原始Tag 列表
        /// </summary>
        public List<Data.Dtos.TagDto> OriginalTagList { get; set; }

        /// <summary>
        /// 最新的Tag 快照
        /// </summary>
        public List<Data.Dtos.TagDto> NewestTagList { get; set; }

        /// <summary>
        /// 待写入 ts_tag_orig 的点位队列，多线程安全（采集线程入队、DataCommitter 出队）
        /// </summary>
        public ConcurrentQueue<Data.Dtos.TagDto> PendingTagQueue { get; set; }

        public Data.Dtos.DataAcqMonitorDto DaqMonitor { get; set; }

        public ConcurrentDictionary<string, string> GetOrderSnapList { get; set; }

        public MqttServerNbi? MqttServer { get; set; }

        private DataPool()
        {
            OriginalTagList = new List<Data.Dtos.TagDto>();
            NewestTagList = new List<Data.Dtos.TagDto>();
            BufferTagQueue = new ConcurrentQueue<Data.Dtos.TagDto>();
            PendingTagQueue = new ConcurrentQueue<Data.Dtos.TagDto>();
            GetOrderSnapList = new ConcurrentDictionary<string, string>();
        }

        public void Clear()
        {
            OriginalTagList.Clear();
            NewestTagList.Clear();
            BufferTagQueue.Clear();
            PendingTagQueue.Clear();
            GetOrderSnapList.Clear();
            MqttServer = null;
        }
    }
}
