using System.Text;
using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json.Linq;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IIoT.SouthboundInterface
{
    public class LaomaMqttClientSbi : ISouthboundInterface
    {
        // 成员变量
        private IMqttClient? _MqttClient = null; // MQTT 客户端实例
        private string _ServerIP = "127.0.0.1"; // MQTT 服务器地址
        private int _Port = 1883; // MQTT 服务器端口
        private string _UserName = "admin"; // 用户名
        private string _Password = "admin"; // 密码
        private string _TopicName = string.Empty; // 要订阅的主题

        private ServiceState _State = ServiceState.Waiting; // 当前服务状态机状态
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>(); // 本地配置的标签列表

        // 只读属性：获取当前状态
        public ServiceState CurrentState { get => _State; }

        // 属性：监控标签列表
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

        // 事件：当标签值变化时触发
        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="topicName"></param>
        /// <param name="daqDeviceTags"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <summary>将本 MQTT 实例所监控的标签全部上报为断开/不可用（仅限本实例 <see cref="_Tags"/>，不影响其它南向）。</summary>
        private void NotifyAllMonitoredTagsBad()
        {
            if (_Tags == null || _Tags.Count == 0)
                return;

            var list = new List<Data.Dtos.TagDto>(_Tags.Count);
            foreach (var item in _Tags)
            {
                list.Add(new Data.Dtos.TagDto
                {
                    TagId = item.TagId,
                    DeviceId = item.DeviceId,
                    TagType = item.TagType,
                    TagName = item.TagName,
                    TagTopic = item.TagTopic,
                    TagFullName = item.TagFullName,
                    TagAddress = item.TagAddress,
                    CalcMethod = item.CalcMethod,
                    CalcExpression = item.CalcExpression,
                    RwType = item.RwType,
                    ValueType = item.ValueType,
                    DefaultValue = item.DefaultValue,
                    RealtimeValue = null,
                    UploadMethod = item.UploadMethod,
                    Memo = item.Memo,
                    Status = "Bad",
                    ChannelName = item.ChannelName,
                    DeviceName = item.DeviceName,
                    DeviceSn = item.DeviceSn,
                    LastUpdateTime = DateTime.Now,
                });
            }

            OnTagChanged?.Invoke(list);
        }

        public LaomaMqttClientSbi(string host, int port, string topicName, List<Data.Dtos.TagDto> daqDeviceTags, string username, string password)
        {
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
                // 1. 状态检查：防止重复启动
                if (_State == ServiceState.Running || _State == ServiceState.Starting)
                {
                    return;
                }

                // 2. 设置状态为 Starting
                _State = ServiceState.Starting;

                // 3. 初始化客户端
                if (_MqttClient == null)
                {
                    var mqttFactory = new MqttFactory();
                    _MqttClient = mqttFactory.CreateMqttClient();

                    // 先移除（以防万一），再添加
                    _MqttClient.ConnectedAsync -= OnConnectedAsync;
                    _MqttClient.DisconnectedAsync -= OnDisconnectedAsync;
                    _MqttClient.ApplicationMessageReceivedAsync -= OnSubscriberMessageReceived;

                    // 注册事件回调
                    _MqttClient.ConnectedAsync += OnConnectedAsync;
                    _MqttClient.DisconnectedAsync += OnDisconnectedAsync;
                    _MqttClient.ApplicationMessageReceivedAsync += OnSubscriberMessageReceived;
                }

                // 4. 连接循环 (自动重连逻辑)
                // 只要未连接，就一直尝试
                // 原逻辑：外层 while(IsConnected==false) + 单次 ConnectAsync，若服务器不可达时 ConnectAsync 可能长时间后才失败；
                // 且无总时长上限时会一直 await StartMonitor → 看起来像「卡死不返回」。现为单次连接设置超时，并为整轮启动设定总截止时间。
                const int reconnectDelayMs = 3000;
                var giveUpUtc = DateTime.UtcNow.AddMinutes(15);

                while (_MqttClient.IsConnected == false && DateTime.UtcNow < giveUpUtc)
                {
                    var builder = new MqttClientOptionsBuilder()
                        .WithTcpServer(_ServerIP, _Port)
                        .WithCleanSession(true)
                        .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                        .WithTimeout(TimeSpan.FromSeconds(30));

                    if (!string.IsNullOrEmpty(_UserName))
                        builder.WithCredentials(_UserName, _Password);

                    var options = builder.Build();

                    var resultConnect = await _MqttClient.ConnectAsync(options);

                    if (resultConnect.ResultCode == MqttClientConnectResultCode.Success)
                    {
                        var topicFilter = new MqttTopicFilterBuilder().WithTopic(_TopicName).Build();
                        await _MqttClient.SubscribeAsync(topicFilter);
                        break;
                    }

                    await Task.Delay(reconnectDelayMs);
                }

                if (!_MqttClient.IsConnected)
                {
                    _State = ServiceState.Stopped;
                    DataAcqLogger.Logger.Error(
                        $"MqttDataSubscriptionServer Start 超时未成连: {_ServerIP}:{_Port}, 主题 {_TopicName}（已放弃，请检查网络/Broker）。");
                    NotifyAllMonitoredTagsBad();
                    return;
                }

                // 6. 更新状态为 Running
                _State = ServiceState.Running;
                DataAcqLogger.Logger.Info("MqttDataSubscriptionServer Start");
            }
            catch (Exception ex)
            {
                // 更新状态为 Stopped
                _State = ServiceState.Stopped;

                DataAcqLogger.Logger.Error("MqttDataSubscriptionServer Start Exception: " + ex.Message);
                NotifyAllMonitoredTagsBad();
            }
        }

        private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            _State = ServiceState.Stopped;
            DataAcqLogger.Logger.Info("MqttDataSubscriptionServer Disconnected");
            NotifyAllMonitoredTagsBad();

            return Task.CompletedTask;
        }

        private Task OnConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            DataAcqLogger.Logger.Info("MqttDataSubscriptionServer Connected");
            return Task.CompletedTask;
        }

        public async Task StopMonitor()
        {
            try
            {
                if (_MqttClient == null)
                    return;

                // 取消订阅
                await _MqttClient.UnsubscribeAsync(_TopicName);

                // 断开连接
                MqttClientDisconnectOptions options = new MqttClientDisconnectOptions();
                await _MqttClient.DisconnectAsync(options);

                NotifyAllMonitoredTagsBad();

                _MqttClient = null;
                _State = ServiceState.Stopped;
                DataAcqLogger.Logger.Info("MqttDataSubscriptionServer Stop");
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("MqttDataSubscriptionServer Stop Exception: " + ex.Message);
                NotifyAllMonitoredTagsBad();
            }
        }

        /// <summary>
        /// 消息接收与解析
        /// </summary>
        /// <param name="e"></param>
        private Task OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            try
            {
                // 1. 获取主题和 payload
                string topic = e.ApplicationMessage.Topic;

                // 将二进制 payload 转换为 UTF8 字符串
                string jsonText = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
                var tagItems = new List<Data.Dtos.TagDto>();

                // 2. 解析 JSON，包裹 try-catch，防止单条消息搞崩服务
                JObject? result = null;
                try
                {
                    result = JObject.Parse(jsonText);
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error("JSON Analysis Failed: " + ex.Message);
                    NotifyAllMonitoredTagsBad();
                    return Task.CompletedTask;
                }

                // 3. 业务逻辑：根据 devId 匹配设备
                if (result != null)
                {
                    var id = result?["devId"]?.ToString();

                    if (!string.IsNullOrEmpty(id))
                    {
                        // 在本地 _Tags 列表中查找所有属于该设备 (DeviceSn == id) 的标签
                        var daqDeviceTags = _Tags.Where(e => e.DeviceSn == id).ToList();
                        foreach (var item in daqDeviceTags)
                        {
                            // 检查 JSON 的 Data 字段中是否有对应的 TagAddress (测点地址)
                            // 例如: item.TagAddress = "temp"，则查找 result["Data"]["temp"]
                            if (result?["Data"]?[item.TagAddress] == null)
                                continue;

                            // 构造返回对象
                            var tagItem = new Data.Dtos.TagDto
                            {
                                TagId = item.TagId,
                                DeviceId = item.DeviceId,
                                TagType = item.TagType,
                                TagName = item.TagName,
                                TagFullName = item.TagFullName,
                                Status = "Good",
                                TagTopic = item.TagTopic,
                                TagAddress = item.TagAddress,
                                CalcMethod = item.CalcMethod,
                                CalcExpression = item.CalcExpression,
                                RwType = item.RwType,
                                ValueType = item.ValueType,
                                DefaultValue = item.DefaultValue,
                                RealtimeValue = result["Data"]?[item.TagAddress]?.ToString(),
                                UploadMethod = item.UploadMethod,
                                Memo = item.Memo
                            };
                            tagItems.Add(tagItem);
                        }
                    }
                }

                // 4. 如果有解析到的数据，触发事件
                if (tagItems.Count() > 0)
                {
                    OnTagChanged?.Invoke(tagItems);
                }
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("Handle Message Failed: " + ex.Message);
                NotifyAllMonitoredTagsBad();
            }

            return Task.CompletedTask;
        }

        TagDto ISouthboundInterface.Read(TagDto tag)
        {
            throw new NotImplementedException();
        }

        List<TagDto> ISouthboundInterface.ReadList(List<TagDto> tags)
        {
            throw new NotImplementedException();
        }

        bool ISouthboundInterface.Write(TagDto tag)
        {
            throw new NotImplementedException();
        }

        bool ISouthboundInterface.WriteList(List<TagDto> tags)
        {
            throw new NotImplementedException();
        }
    }
}
