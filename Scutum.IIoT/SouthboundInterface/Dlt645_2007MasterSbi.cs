using Scutum.Data.Dtos;
using Scutum.DataAcq.Events;
using System.IO.Ports;
using TouchSocket.Core;

namespace Scutum.DataAcq.SouthboundInterface
{
    /// <summary>
    /// DL/T645 2007 多功能电表通讯协议
    /// </summary>
    public class Dlt645_2007MasterSbi : ISouthboundInterface
    {
        private List<DaqDeviceTag> _Tags = new List<DaqDeviceTag>();
        public List<DaqDeviceTag> MonitoredTags { get => _Tags; set => _Tags = value; }
        private bool _IsRunning = false;
        public bool IsMonitorRunning => _IsRunning;

        private ThingsGateway.Foundation.Dlt645.Dlt645_2007Master? _Master;
        private ThingsGateway.Foundation.IChannel _Channel;
        private Task? _Task;
        public event TagValueChangedEventHandler? OnTagChanged;


        public Dlt645_2007MasterSbi()
        {
            TouchSocketConfig touchSocketConfig = new TouchSocketConfig();
            _Channel = touchSocketConfig.GetTcpClientWithIPHost("127.0.0.1:21345"); 
            _Master = new ThingsGateway.Foundation.Dlt645.Dlt645_2007Master(_Channel);
        }

        ~Dlt645_2007MasterSbi()
        {
            _Master = null;
        }

        public Task StartMonitor()
        {
            throw new NotImplementedException();
        }

        public Task StopMonitor()
        {
            throw new NotImplementedException();
        }

        public DaqDeviceTag Read(DaqDeviceTag tag)
        {
            var result = tag.Clone() as DaqDeviceTag;
            result.TagValue = string.Empty;
            if (_Master != null)
            {
                _Master.Station = "311111111114";//表号   
                // 警告：在同步方法中使用 .Result 可能导致死锁
                // 如果可能，建议将调用方改为异步方法
                var data = _Master.ReadDoubleAsync("02010100").ConfigureAwait(false).GetAwaiter().GetResult();
                result.TagValue = data.Content.ToString();
            }
            return result;
        }

        public List<DaqDeviceTag> ReadList(List<DaqDeviceTag> tags)
        {
            throw new NotImplementedException();
        }

        public bool Write(DaqDeviceTag tag)
        {
            throw new NotImplementedException();
        }

        public bool WriteList(List<DaqDeviceTag> tags)
        {
            throw new NotImplementedException();
        }
    }
}
