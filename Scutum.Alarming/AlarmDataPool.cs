using System.Collections.Concurrent;
using Scutum.Data.Dtos;

namespace Scutum.Alarming
{
    public class AlarmDataPool
    {
        public static readonly object LockObject = new object();
        private static AlarmDataPool? _Instance = null;
        public static AlarmDataPool Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new AlarmDataPool();
                return _Instance;
            }
        }
        /// <summary>
        /// 报警设置
        /// </summary>
        public List<AlarmSettingDto> AlarmSettingList { get; set; }
        /// <summary>
        /// 报警最新快照
        /// </summary>
        public List<AlarmStatusDto> NewestAlarmList { get; set; }
        public ConcurrentQueue<AlarmStatusDto> PendingAlarmQueue { get; set; }

        private AlarmDataPool()
        {
            AlarmSettingList = new List<AlarmSettingDto>();
            NewestAlarmList = new List<AlarmStatusDto>();
            PendingAlarmQueue = new ConcurrentQueue<AlarmStatusDto>();
        }

        public void Clear()
        {
            AlarmSettingList.Clear();
            NewestAlarmList.Clear();
            PendingAlarmQueue.Clear();
        }
    }
}
