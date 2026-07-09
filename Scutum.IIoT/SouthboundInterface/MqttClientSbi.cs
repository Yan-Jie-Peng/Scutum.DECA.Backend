using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MQTTnet;
using MQTTnet.Client;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IIoT.Helpers;

namespace Scutum.IIoT.SouthboundInterface
{
    public class MqttClientSbi : ISouthboundInterface
    {
        private readonly IDbContextFactory<ScutumContext> _dbContextFactory;
        private IMqttClient? _MqttClient = null;
        public string _ServerIP = "127.0.0.1";
        public int _Port = 1883;
        public string _UserName = "admin";
        public string _Password = "admin";
        private string _TopicName = string.Empty;
        private ServiceState _State = ServiceState.Waiting;
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>();
        public List<Data.Dtos.TagDto> MonitoredTags
        {
            get
            {
                return _Tags;
            }
            set
            {
                _Tags = value;
            }
        }
        public ServiceState CurrentState { get => _State; }
        private string LogPrefix => $"[MqttClientSbi {_ServerIP}:{_Port}]";

        private static readonly JsonSerializerOptions MqttGetOrderJsonOptions = new()
        {
            Converters = { new FlexibleDateTimeJsonConverter() }
        };

        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        public MqttClientSbi(
            IDbContextFactory<ScutumContext> dbContextFactory,
            string host,
            int port,
            string topicName,
            List<Data.Dtos.TagDto> daqDeviceTags,
            string username,
            string password)
        {
            _dbContextFactory = dbContextFactory;
            _ServerIP = host;
            _Port = port;
            _UserName = username;
            _Password = password;
            _TopicName = topicName;
            _Tags = daqDeviceTags;
        }

        public async Task StartMonitor()
        {
            try
            {
                // 已经在运行或正在启动，无需操作
                if (_State == ServiceState.Running || _State == ServiceState.Starting)
                {
                    return;
                }

                // 原子性地修改状态为 Starting
                _State = ServiceState.Starting;

                if (_MqttClient == null)
                {
                    var mqttFactory = new MqttFactory();
                    _MqttClient = mqttFactory.CreateMqttClient();
                    _MqttClient.ConnectedAsync += OnConnectedAsync;
                    _MqttClient.DisconnectedAsync += OnDisconnectedAsync;
                    _MqttClient.ApplicationMessageReceivedAsync += OnSubscriberMessageReceived;
                }

                // 连接循环（自动重连）- 单次连接设置超时，整轮启动设置总截止时间
                const int reconnectDelayMs = 3000;
                var giveUpUtc = DateTime.UtcNow.AddMinutes(15);

                while (_MqttClient.IsConnected == false && DateTime.UtcNow < giveUpUtc)
                {
                    var options = new MqttClientOptionsBuilder()
                        .WithTcpServer(_ServerIP, _Port)
                        .Build();
                    if (!string.IsNullOrEmpty(_UserName))
                        options.Credentials = new MqttClientCredentials(_UserName, Encoding.UTF8.GetBytes(_Password));
                    options.CleanSession = true;
                    options.KeepAlivePeriod = TimeSpan.FromSeconds(60);
                    var resultConnect = await _MqttClient.ConnectAsync(options);
                    if (resultConnect.ResultCode == MqttClientConnectResultCode.Success)
                    {
                        var topicFilter = new MqttTopicFilterBuilder().WithTopic(_TopicName).Build();
                        await _MqttClient.SubscribeAsync(topicFilter);
                        break;
                    }
                    else
                        await Task.Delay(reconnectDelayMs);
                }

                if (!_MqttClient.IsConnected)
                {
                    _State = ServiceState.Stopped;
                    DataAcqLogger.Logger.Error(
                        $"{LogPrefix} Start 超时未成连, 主题 {_TopicName}（已放弃，请检查网络/Broker）。");
                    return;
                }

                _State = ServiceState.Running;
                DataAcqLogger.Logger.Info($"{LogPrefix} Start");

            }
            catch (Exception ex)
            {
                _State = ServiceState.Stopped;
                DataAcqLogger.Logger.Error($"{LogPrefix} Start Exception", ex);
            }
        }

        private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            _State = ServiceState.Stopped;
            return Task.CompletedTask;
        }

        private Task OnConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            DataAcqLogger.Logger.Info($"{LogPrefix} Connected");
            return Task.CompletedTask;
        }

        public async Task StopMonitor()
        {
            try
            {
                if (_MqttClient == null) return;
                await _MqttClient.UnsubscribeAsync(_TopicName);
                MqttClientDisconnectOptions options = new MqttClientDisconnectOptions();
                _MqttClient?.DisconnectAsync(options);
                _MqttClient = null;
                _State = ServiceState.Stopped;
                DataAcqLogger.Logger.Info($"{LogPrefix} Stop");
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} Stop Exception", ex);
            }
        }

        private Task OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            string topic = e.ApplicationMessage.Topic;
            string jsonText = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
            if (topic.StartsWith("DECA"))
            {
                try
                {
                    var topicMembers = topic.Split('/').ToList();
                    if (topicMembers.Count == 4)
                    {
                        var eqCode = topicMembers[1];
                        var businessType = topicMembers[3];
                        if (topicMembers[2] == "Publish")
                        {
                            switch (businessType)
                            {
                                case "HeartBeat":
                                    { }
                                    break;
                                case "GetOrder":
                                    {
                                        var result = JsonSerializer.Deserialize<MqttGetOrderDto>(jsonText, MqttGetOrderJsonOptions);
                                        DataAcqLogger.Logger.Info($"Mqtt GetOrder Serializer Success");
                                        if (result != null && result.GetOrder.Count > 0)
                                        {
                                            if (!DataPool.Instance.GetOrderSnapList.ContainsKey(eqCode))
                                            {
                                                DataPool.Instance.GetOrderSnapList.TryAdd(eqCode, "");
                                            }
                                            var currentStatus = DataPool.Instance.GetOrderSnapList[eqCode];
                                            if ((string.IsNullOrEmpty(currentStatus) || currentStatus == "0") && result.GetOrder[0].ToString() == "1")
                                            {
                                                DataAcqLogger.Logger.Info($"Get Current WorkOrder of {eqCode}");
                                                _ = PublishWorkOrderAsync(eqCode);
                                            }
                                            //更新快照
                                            if (currentStatus != result.GetOrder[0].ToString())
                                            {
                                                DataPool.Instance.GetOrderSnapList[eqCode] = result.GetOrder[0].ToString();
                                                DataAcqLogger.Logger.Info($"Mqtt GetOrder Update Snapshot");
                                            }
                                        }
                                        else
                                        {
                                            DataAcqLogger.Logger.Info($"Mqtt GetOrder Serializer Result is null");
                                        }
                                    }
                                    break;
                                case "Data":
                                    { }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error($"{LogPrefix} Received Exception", ex);
                }
            }

            return Task.CompletedTask;
        }

        private async Task PublishWorkOrderAsync(string eqCode)
        {
            try
            {
                using var db = _dbContextFactory.CreateDbContext();
                var activeStatus = RcdStatus.Active.ToInt32();
                var scheduledStatus = WorkOrderStatus.Scheduled.ToInt32();

                var orderInfo = await (
                    from eq in db.Eq.AsNoTracking()
                    where eq.EqCode == eqCode
                    join eua in db.EqUnitAsgmt.AsNoTracking() on eq.EqId equals eua.EqId
                    where eua.IsHost
                    join wu in db.WorkUnit.AsNoTracking() on eua.WorkUnitId equals wu.WorkUnitId
                    join woca in db.WorkOrderCenterAsgmt.AsNoTracking() on wu.WorkCenterId equals woca.WorkCenterId
                    where woca.RcdStatus == activeStatus
                    join wo in db.WorkOrder.AsNoTracking() on woca.WorkOrderId equals wo.WorkOrderId
                    where wo.WorkOrderStatus == scheduledStatus
                    join inv in db.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                    from inv in invGrp.DefaultIfEmpty()
                    join mo in db.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId into moGrp
                    from mo in moGrp.DefaultIfEmpty()
                    orderby wo.PlanStartAt
                    select new MqttPublishOrderDto
                    {
                        WorkOrderId = wo.WorkOrderId,
                        WorkOrderNo = wo.WorkOrderNo,
                        MfgOrderNo = mo != null ? mo.MfgOrderNo : string.Empty,
                        Qty = wo.Qty,
                        PlanStartAt = wo.PlanStartAt,
                        PlanEndAt = wo.PlanEndAt,
                        ProductCode = inv != null ? inv.InventoryCode : string.Empty,
                        ProductName = inv != null ? inv.InventoryName : string.Empty,
                    }).FirstOrDefaultAsync();

                if (orderInfo == null)
                {
                    DataAcqLogger.Logger.Info($"{LogPrefix} GetOrder 未找到已下达工单, eqCode={eqCode}");
                    return;
                }

                var mqttServer = DataPool.Instance.MqttServer;
                if (mqttServer == null || mqttServer.CurrentState != ServiceState.Running)
                {
                    DataAcqLogger.Logger.Info($"{LogPrefix} GetOrder MqttServer 未就绪, eqCode={eqCode}");
                    return;
                }

                var topic = $"DECA/{eqCode}/Subscribe/GetOrder";
                var json = JsonSerializer.Serialize(orderInfo);
                await mqttServer.PublishAsync(topic, json);
                DataAcqLogger.Logger.Info($"{LogPrefix} GetOrder 已推送工单 {orderInfo.WorkOrderNo}, eqCode={eqCode}");
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} GetOrder 推送工单异常, eqCode={eqCode}", ex);
            }
        }

    }
}
