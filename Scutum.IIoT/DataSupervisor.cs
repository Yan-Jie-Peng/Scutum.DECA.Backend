using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Models;
using Scutum.IIoT.Helpers;
using Scutum.IIoT.NorthboundInterface;
using Scutum.IIoT.SouthboundInterface;
using System.Threading;

namespace Scutum.IIoT
{
    /// <summary>
    /// 数据采集监督器
    /// 启动南向采集、北向协议、数据处理线程、数据提交线程
    /// 数据点位配置变更后重启对应的数据采集服务
    /// 守护南向采集、北向协议、数据处理线程、数据提交线程
    /// </summary>
    public class DataSupervisor
    {
        #region 私有字段

        private readonly IDbContextFactory<ScutumContext> _dbContextFactory;
        private readonly AppSettingArgs _appSettings;

        // 南向服务列表
        private readonly List<ISouthboundInterface> _sbiServers = new();
        // 北向服务列表
        private readonly List<INorthboundInterface> _nbiServers = new();

        private Task _task;
        private bool _isInit;
        private bool _isRunning;
        private DateTime _startDateTime = DateTime.MinValue;
        private int _interval = 10000;

        // 辅助类
        private TagQueryHelper _tagQueryHelper;

        // 守护启动/停止并发限流（最多 4 个并发）
        private readonly SemaphoreSlim _guardGate = new(4, 4);

        #endregion

        #region 公共属性

        public List<ISouthboundInterface> SbiServers => _sbiServers;
        public List<INorthboundInterface> NbiServers => _nbiServers;
        public bool IsRunning { get => _isRunning; set => _isRunning = value; }
        public DateTime StartDateTime { get => _startDateTime; set => _startDateTime = value; }
        public int Interval { get => _interval; set => _interval = value; }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        public DataSupervisor(IDbContextFactory<ScutumContext> dbContextFactory, AppSettingArgs appSettings)
        {
            _dbContextFactory = dbContextFactory;
            _appSettings = appSettings;
            _tagQueryHelper = new TagQueryHelper(dbContextFactory);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化数据采集系统
        /// </summary>
        private void Initialize()
        {
            try
            {
                // 清空现场
                DataPool.Instance.Clear();

                // 初始化各个子系统
                InitializeNorthboundServices();
                InitializeTagData();
                InitializeSouthboundServices();

                _isInit = true;
                DataAcqLogger.Logger.Info("【DaqSupervisor】Initialize Successful");
            }
            catch (Exception ex)
            {
                _isInit = false;
                DataAcqLogger.Logger.Error($"【DaqSupervisor】Initialize Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// 初始化北向服务
        /// </summary>
        private void InitializeNorthboundServices()
        {
            var mqttServer = new MqttServerNbi(
                _appSettings.MqttPort,
                _appSettings.MqttUserName,
                _appSettings.MqttPassword);
            _nbiServers.Add(mqttServer);
        }

        /// <summary>
        /// 初始化 Tag 数据
        /// </summary>
        private void InitializeTagData()
        {
            // 获取所有设备的 Tag 数据
            var opcUaTags = _tagQueryHelper.GetOpcUaDeviceTags();
            var modbusTags = _tagQueryHelper.GetModbusTcpDeviceTags();
            var mqttTags = _tagQueryHelper.GetMqttDeviceTags();

            // 添加到数据池
            AddTagsToDataPool(opcUaTags);
            AddTagsToDataPool(modbusTags);
            AddTagsToDataPool(mqttTags);

            // 如需启用 Socket 设备，取消以下注释
            // var socketTags = _tagQueryHelper.GetSocketDeviceTags();
            // AddTagsToDataPool(socketTags);
        }

        /// <summary>
        /// 将 Tag 列表添加到数据池
        /// </summary>
        private void AddTagsToDataPool(List<Data.Dtos.TagDto> tags)
        {
            DataPool.Instance.OriginalTagList.AddRange(tags);
            DataPool.Instance.NewestTagList.AddRange(tags);
        }

        /// <summary>
        /// 初始化南向服务
        /// </summary>
        private void InitializeSouthboundServices()
        {
            InitializeModbusTcpServers();
            InitializeOpcUaServers();
            InitializeMqttClients();

            // 如需启用 Socket 设备，取消以下注释
            // InitializeSocketServers();
        }

        /// <summary>
        /// 初始化 ModbusTCP 服务
        /// </summary>
        private void InitializeModbusTcpServers()
        {
            using var db = _dbContextFactory.CreateDbContext();
            var servers = (from a in db.ModbusTcpDevice
                           join b in db.Device on a.DeviceId equals b.DeviceId
                           join c in db.Channel on b.ChannelId equals c.ChannelId
                           join d in db.TcpipChannel on b.ChannelId equals d.ChannelId
                           where b.IsEnable == true
                           select new
                           {
                               a.DeviceId,
                               c.ScanInterval,
                               d.IPAddress,
                               d.Port,
                           }).ToList();

            foreach (var server in servers)
            {
                var tags = GetIoTags(server.DeviceId);
                var sbi = SbiFactory.CreateModbusTcpClient(server.IPAddress, server.Port, tags, server.ScanInterval);
                sbi.OnTagChanged += OnTagChanged;
                _sbiServers.Add(sbi);
            }
        }

        /// <summary>
        /// 初始化 OpcUa 服务
        /// </summary>
        private void InitializeOpcUaServers()
        {
            using var db = _dbContextFactory.CreateDbContext();
            var servers = (from a in db.OpcUaDevice
                           join b in db.Device on a.DeviceId equals b.DeviceId
                           join c in db.Channel on b.ChannelId equals c.ChannelId
                           join d in db.TcpipChannel on b.ChannelId equals d.ChannelId
                           where b.IsEnable == true
                           select new
                           {
                               a.DeviceId,
                               b.DeviceName,
                               a.EndpointUrl,
                               a.UserName,
                               a.Password,
                               c.ScanInterval,
                               d.IPAddress,
                               d.Port,
                           }).ToList();

            foreach (var server in servers)
            {
                var tags = GetIoTags(server.DeviceId);
                var sbi = SbiFactory.CreateOpcUaClient(
                    server.EndpointUrl,
                    server.DeviceName,
                    server.UserName,
                    server.Password,
                    server.ScanInterval);

                if (sbi is OpcUaClientSbi opcUaClient)
                {
                    opcUaClient.MonitoredTags = tags;
                }

                sbi.OnTagChanged += OnTagChanged;
                _sbiServers.Add(sbi);
            }
        }

        /// <summary>
        /// 初始化 Mqtt 客户端
        /// </summary>
        private void InitializeMqttClients()
        {
            using var db = _dbContextFactory.CreateDbContext();
            var servers = (from a in db.MqttDevice
                           join b in db.Device on a.DeviceId equals b.DeviceId
                           join c in db.Channel on b.ChannelId equals c.ChannelId
                           join d in db.TcpipChannel on b.ChannelId equals d.ChannelId
                           join e in db.DeviceType on b.DeviceTypeId equals e.DeviceTypeId
                           where b.IsEnable == true
                           select new
                           {
                               a.DeviceId,
                               b.DeviceName,
                               b.Memo,
                               a.UserName,
                               a.Password,
                               c.ScanInterval,
                               d.IPAddress,
                               d.Port,
                               e.DeviceTypeCode
                           }).ToList();

            foreach (var server in servers)
            {
                var topics = db.Tag.Where(a => a.DeviceId == server.DeviceId).Select(a => a.TagTopic).Distinct().ToList();

                foreach (var topic in topics)
                {
                    // 注意调整
                    var tags = GetMqttTags(server.DeviceId, topic, server.DeviceTypeCode);
                    if (tags.Count == 0)
                        continue;

                    var sbi = SbiFactory.CreateMqttClient(
                        server.DeviceTypeCode,
                        server.IPAddress,
                        server.Port,
                        topic,
                        tags,
                        server.UserName,
                        server.Password);

                    sbi.OnTagChanged += OnTagChanged;
                    _sbiServers.Add(sbi);
                }
            }
        }

        /// <summary>
        /// 获取设备 IO 类型 Tag
        /// </summary>
        private List<Data.Dtos.TagDto> GetIoTags(int deviceId)
        {
            return DataPool.Instance.OriginalTagList
                .Where(t => t.DeviceId == deviceId && t.TagType == (int)TagType.IO)
                .ToList();
        }

        /// <summary>
        /// 获取 MQTT 设备 Tag
        /// </summary>
        private List<Data.Dtos.TagDto> GetMqttTags(int deviceId, string topic, string vendorType)
        {
            var query = DataPool.Instance.OriginalTagList
                .Where(t => t.DeviceId == deviceId && t.TagTopic == topic &&
                           (t.TagType == (int)TagType.System ||
                            t.TagType == (int)TagType.User ||
                            t.TagType == (int)TagType.IO));

            return query.ToList();
        }

        #endregion

        #region 服务生命周期

        /// <summary>
        /// 启动数据采集服务
        /// </summary>
        public void Startup()
        {
            try
            {
                var monitor = new Data.Dtos.DataAcqMonitorDto();
                DataPool.Instance.DaqMonitor = monitor;
                DataPool.Instance.DaqMonitor.DataAcqStatus = 1;

                _isRunning = true;
                StartDateTime = DateTime.Now;
                _task = new Task(DoWork);
                _task.Start();

                DataPool.Instance.DaqMonitor.DataAcqStatus = 3;
                DataAcqLogger.Logger.Info("【DaqSupervisor】Start");
            }
            catch (Exception ex)
            {
                DataPool.Instance.DaqMonitor.DataAcqStatus = 2;
                Shutdown();
                DataAcqLogger.Logger.Error($"【DaqSupervisor】Start Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// 关闭数据采集服务
        /// </summary>
        public void Shutdown()
        {
            try
            {
                DataPool.Instance.DaqMonitor.DataAcqStatus = 4;

                // 关闭南向北向服务（等待完成，带超时保护）
                StopSouthboundServicesAsync(TimeSpan.FromSeconds(30)).GetAwaiter().GetResult();
                StopNorthboundServicesAsync(TimeSpan.FromSeconds(30)).GetAwaiter().GetResult();

                // 先停数据处理，再刷盘并等待提交器排空待提交队列
                DataProcessor.Instance.Shutdown();
                DataCommitter.Instance.Shutdown();

                DataPool.Instance.DaqMonitor.DataAcqStatus = 0;
                _isRunning = false;
                _isInit = false;
                Thread.Sleep(20);

                DataAcqLogger.Logger.Info("【DaqSupervisor】Stop.");
            }
            catch (Exception ex)
            {
                DataPool.Instance.DaqMonitor.DataAcqStatus = 5;
                DataAcqLogger.Logger.Error($"【DaqSupervisor】Stop Exception: {ex.Message}");
            }
        }

        /// <summary>
        /// 停止所有南向服务（异步，带超时保护）
        /// </summary>
        private async Task StopSouthboundServicesAsync(TimeSpan timeout)
        {
            var sbiWrappers = new List<Task>();
            foreach (var server in _sbiServers)
            {
                if (server.CurrentState == ServiceState.Running)
                {
                    sbiWrappers.Add(WrapStopAsync(server.StopMonitor, "南向"));
                }
            }

            if (sbiWrappers.Count == 0)
                return;

            var allDone = Task.WhenAll(sbiWrappers);
            var completed = await Task.WhenAny(allDone, Task.Delay(timeout));
            if (completed != allDone)
            {
                var pendingCount = sbiWrappers.Count(t => !t.IsCompleted);
                DataAcqLogger.Logger.Warn(
                    $"【DaqSupervisor】停止南向超时（{timeout.TotalSeconds}s），{pendingCount} 个服务未完成");
            }
        }

        /// <summary>
        /// 停止所有北向服务（异步，带超时保护）
        /// </summary>
        private async Task StopNorthboundServicesAsync(TimeSpan timeout)
        {
            var nbiWrappers = new List<Task>();
            foreach (var server in _nbiServers)
            {
                if (server.CurrentState == ServiceState.Running)
                {
                    nbiWrappers.Add(WrapStopAsync(server.Shutdown, "北向"));
                }
            }

            if (nbiWrappers.Count == 0)
                return;

            var allDone = Task.WhenAll(nbiWrappers);
            var completed = await Task.WhenAny(allDone, Task.Delay(timeout));
            if (completed != allDone)
            {
                var pendingCount = nbiWrappers.Count(t => !t.IsCompleted);
                DataAcqLogger.Logger.Warn(
                    $"【DaqSupervisor】停止北向超时（{timeout.TotalSeconds}s），{pendingCount} 个服务未完成");
            }
        }

        /// <summary>
        /// 包装异步停止操作，隔离单个异常不影响其它任务
        /// </summary>
        private static async Task WrapStopAsync(Func<Task> stopAction, string label)
        {
            try
            {
                await stopAction();
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"【DaqSupervisor】停止{label}异常: {ex.Message}");
            }
        }

        #endregion

        #region 工作线程

        /// <summary>
        /// 主工作循环
        /// </summary>
        private void DoWork()
        {
            while (IsRunning)
            {
                Thread.Sleep(Interval);

                try
                {
                    // 检查是否需要初始化
                    if (!_isInit)
                    {
                        ReinitializeServices();
                    }

                    // 守护各服务
                    GuardSouthboundServices();
                    GuardNorthboundServices();
                    GuardDataServices();
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error($"【DaqSupervisor】Unknown Exception: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 重新初始化服务
        /// </summary>
        private void ReinitializeServices()
        {
            // 先停止数据处理/提交，避免 Clear()/重建期间与后台线程并发
            DataProcessor.Instance.Shutdown();
            DataCommitter.Instance.Shutdown();

            // 尽力把队列里已有的数据落库，避免清空时丢数
            DataCommitter.Instance.FlushPendingTagsBeforeClear();

            _sbiServers.Clear();
            _nbiServers.Clear();
            lock (DataPool.LockObject)
            {
                Initialize();
            }
        }

        /// <summary>
        /// 守护南向服务
        /// </summary>
        private void GuardSouthboundServices()
        {
            foreach (var server in _sbiServers)
            {
                var currentState = server.CurrentState;

                if (currentState is ServiceState.Running or ServiceState.Starting)
                    continue;

                if (currentState is ServiceState.Waiting or ServiceState.Stopped)
                {
                    _ = SafeGuardStartAsync(server.StartMonitor, "南向");
                }
            }
        }

        /// <summary>
        /// 守护北向服务
        /// </summary>
        private void GuardNorthboundServices()
        {
            foreach (var server in _nbiServers)
            {
                var currentState = server.CurrentState;

                if (currentState is ServiceState.Running or ServiceState.Starting)
                    continue;

                if (currentState is ServiceState.Waiting or ServiceState.Stopped)
                {
                    _ = SafeGuardStartAsync(server.Startup, "北向");
                }
            }
        }

        /// <summary>
        /// 带限流和异常保护的异步启动封装
        /// </summary>
        private async Task SafeGuardStartAsync(Func<Task> startAction, string label)
        {
            try
            {
                await _guardGate.WaitAsync();
                await startAction();
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"【DaqSupervisor】守护启动{label}异常: {ex.Message}");
            }
            finally
            {
                _guardGate.Release();
            }
        }

        /// <summary>
        /// 守护数据处理服务
        /// </summary>
        private void GuardDataServices()
        {
            if (!DataCommitter.Instance.IsRunning)
            {
                DataCommitter.Instance.Startup();
            }

            if (!DataProcessor.Instance.IsRunning)
            {
                DataProcessor.Instance.Startup();
            }
        }

        #endregion

        #region 事件处理

        /// <summary>
        /// Tag 变更事件处理
        /// </summary>
        public void OnTagChanged(List<Data.Dtos.TagDto> tagDtos)
        {
            if (tagDtos == null || tagDtos.Count == 0)
                return;

            // BufferTagQueue 已是并发队列，不再需要阻塞采集回调线程
            foreach (var tag in tagDtos)
            {
                tag.LastUpdateTime = DateTime.Now;
                DataPool.Instance.BufferTagQueue.Enqueue(tag);
            }
        }

        #endregion

    }
}
