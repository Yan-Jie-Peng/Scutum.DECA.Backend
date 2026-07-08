using System.Text;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IIoT.NorthboundInterface
{
    public class MqttServerNbi : INorthboundInterface
    {
        // 成员变量
        private MQTTnet.Server.MqttServer? _MqttServer = null; // MQTT 服务器实例
        private int _Port = 60000; // 监听端口，默认 60000
        private string _UserName = "admin"; // 默认用户名
        private string _Password = "admin"; // 默认密码

        private List<string> _TopicNames = new List<string>(); // 允许订阅的主题列表（当前未实际使用）
        private List<TagDto> _Tags = new List<TagDto>(); // 采集标签列表（当前未实际使用）

        private ServiceState _State = ServiceState.Waiting; // 当前服务状态机状态
        private DateTime _StartTime = DateTime.MinValue;

        // 属性
        public List<Data.Dtos.TagDto> Tags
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

        public DateTime StartDateTime { get => _StartTime; set => _StartTime = value; }

        // 事件：当标签值变化时触发（用于向上层业务推送数据）
        public event Events.TagValueChangedEventHandler? OnTagChanged;

        /// <summary>
        /// 全参数构造函数
        /// </summary>
        /// <param name="port"></param>
        /// <param name="topicNames"></param>
        /// <param name="daqDeviceTags"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        public MqttServerNbi(int port, List<string> topicNames, List<TagDto> daqDeviceTags, string username, string password)
        {
            _Port = port;
            _UserName = username;
            _Password = password;
            _TopicNames = topicNames;
            _Tags = daqDeviceTags;
        }

        /// <summary>
        /// 简化构造函数（只配置端口和账号）
        /// </summary>
        /// <param name="port"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        public MqttServerNbi(int port, string username, string password)
        {
            _Port = port;
            _UserName = username;
            _Password = password;
        }

        public async Task Startup()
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

                // 如果服务器实例不存在，则创建
                if (_MqttServer == null)
                {
                    // 1. 构建配置选项
                    var optionsBuilder = new MqttServerOptionsBuilder()
                        .WithDefaultEndpoint() // 启用默认 TCP 端点
                        .WithDefaultEndpointPort(_Port) // 设置端口
                        .WithKeepAlive() // 启用保活机制
                        .Build();

                    // 2. 创建工厂并生成服务器实例
                    var mqttFactory = new MqttFactory();
                    _MqttServer = mqttFactory.CreateMqttServer(optionsBuilder) as MQTTnet.Server.MqttServer;

                    // 3. 注册事件处理器
                    _MqttServer.ValidatingConnectionAsync += _MqttServer_ValidatingConnectionAsync; // 连接验证
                    _MqttServer.ClientConnectedAsync += _MqttServer_ClientConnectedAsync; // 客户端连接成功
                    _MqttServer.ClientDisconnectedAsync += _MqttServer_ClientDisconnectedAsync; // 客户端断开
                    _MqttServer.InterceptingPublishAsync += _MqttServer_InterceptingPublishAsync; // 拦截发布消息（处理数据）
                    _MqttServer.InterceptingSubscriptionAsync += _MqttServer_InterceptingSubscriptionAsync; // 拦截订阅请求
                }

                // 4. 启动服务器
                await _MqttServer.StartAsync();

                // 5. 更新内部状态
                _State = ServiceState.Running;
                _StartTime = DateTime.Now; // 建议加上这行，否则 StartDateTime 不会自动更新

                // 6. 更新全局监控池 (DataPool)
                // 检查监控列表中是否已存在该 MQTT 服务器
                if (!DataPool.Instance.DaqMonitor.Nbis.Any(m => m.ServerType == "MQTT" && m.ServerPort == _Port))
                {
                    // 不存在则添加新监控对象
                    ServerMonitorDto serverMonitor = new ServerMonitorDto()
                    {
                        ServerType = "MQTT",
                        ServerPort = _Port,
                        UserName = _UserName,
                        Password = _Password,
                        RunningStatus = false,
                        ConnectStatus = false
                    };
                    DataPool.Instance.DaqMonitor.Nbis.Add(serverMonitor);
                }

                // 更新运行状态为 true
                DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).RunningStatus = true;

                // 如果服务器确实启动成功，更新连接状态
                if (_MqttServer.IsStarted)
                {
                    DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).ConnectStatus = true;
                }

                DataAcqLogger.Logger.Info("Mqtt Server Startup: 启动成功");
            }
            catch (Exception ex)
            {
                // 异常处理：状态设为 Stopped
                _State = ServiceState.Stopped;

                DataAcqLogger.Logger.Error("Mqtt Server Startup: 启动失败，失败信息：" + ex.Message);
            }
        }

        public async Task PublishAsync(string topic, string payload)
        {
            if (_MqttServer == null || !_MqttServer.IsStarted)
                return;

            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(Encoding.UTF8.GetBytes(payload))
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            await _MqttServer.InjectApplicationMessage(new InjectedMqttApplicationMessage(message)
            {
                SenderClientId = "DECA.Server"
            });
        }

        public async Task Shutdown()
        {
            try
            {
                if (_MqttServer == null)
                    return;

                // 停止服务器
                await _MqttServer.StopAsync();
                // 释放引用
                _MqttServer = null;
                _State = ServiceState.Stopped;

                // 更新全局监控池状态
                if (DataPool.Instance.DaqMonitor.Nbis.Any(m => m.ServerType == "MQTT" && m.ServerPort == _Port))
                {
                    var monitor = DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port);

                    monitor.RunningStatus = false;
                    monitor.ConnectStatus = false;
                }

                DataAcqLogger.Logger.Info("Mqtt Server Shutdown: 停止成功");
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("Mqtt Server Shutdown: 停止失败，失败信息：" + ex.Message);
            }
        }

        private Task _MqttServer_ValidatingConnectionAsync(ValidatingConnectionEventArgs arg)
        {
            string userName = arg.UserName;
            string password = arg.Password;

            // 简单的明文密码比对
            if (userName != _UserName)
                throw new Exception("用户名不正确");

            if (password != _Password)
                throw new Exception("密码不正确");

            DataAcqLogger.Logger.Info("MqttClient Validated.ClientId is " + arg.ClientId);
            return Task.CompletedTask;
        }

        private Task _MqttServer_ClientConnectedAsync(ClientConnectedEventArgs arg)
        {
            // 查找对应的监控对象
            if (DataPool.Instance.DaqMonitor.Nbis.Any(m => m.ServerType == "MQTT" && m.ServerPort == _Port))
            {
                if (DataPool.Instance.DaqMonitor.Nbis.Any(m => m.Client.Any(n => n.ClientId == arg.ClientId)))
                {
                    // 更新状态为在线
                    DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).Client.First(m => m.ClientId == arg.ClientId).Status = true;
                }
                else
                {
                    // 新增客户端记录
                    DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).Client.Add(new Client()
                    {
                        Status = true,
                        ClientId = arg.ClientId
                    });
                }
            }

            DataAcqLogger.Logger.Info("MqttClient Connected.ClientId is " + arg.ClientId);
            return Task.CompletedTask;
        }

        private Task _MqttServer_ClientDisconnectedAsync(ClientDisconnectedEventArgs arg)
        {
            if (DataPool.Instance.DaqMonitor.Nbis.Any(m => m.ServerType == "MQTT" && m.ServerPort == _Port))
            {
                if (DataPool.Instance.DaqMonitor.Nbis.Any(m => m.Client.Any(n => n.ClientId == arg.ClientId)))
                {
                    DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).Client.First(m => m.ClientId == arg.ClientId).Status = false;
                }
                else
                {
                    DataPool.Instance.DaqMonitor.Nbis.First(m => m.ServerType == "MQTT" && m.ServerPort == _Port).Client.Add(new Client()
                    {
                        Status = false,
                        ClientId = arg.ClientId
                    });
                }
            }

            DataAcqLogger.Logger.Info("MqttClient Disconnected.ClientId is " + arg.ClientId);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 消息拦截 (InterceptingPublishAsync) - 核心业务逻辑
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private Task _MqttServer_InterceptingPublishAsync(InterceptingPublishEventArgs arg)
        {
            // 当前版本服务器只转发消息，不处理业务逻辑
            return Task.CompletedTask;
        }

        /// <summary>
        /// 订阅拦截 (InterceptingSubscriptionAsync)
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private Task _MqttServer_InterceptingSubscriptionAsync(InterceptingSubscriptionEventArgs arg)
        {
            // 可以在这里限制客户端只能订阅特定的 Topic
            // 当前为空，允许订阅任意主题
            return Task.CompletedTask;
        }
    }
}

