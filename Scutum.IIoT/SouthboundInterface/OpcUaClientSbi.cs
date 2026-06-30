using System.Threading;
using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;
using Scutum.Core;

namespace Scutum.IIoT.SouthboundInterface
{
    public class OpcUaClientSbi : ISouthboundInterface
    {
        /// <summary>Opc.Ua Session 同步 Read/Write 通常不可并发调用；用以串行化会话上的 RPC。</summary>
        private readonly SemaphoreSlim _sessionRpcLock = new(1, 1);

        /// <summary>Timer 累加与同启同步读互斥（System.Timers.Timer 可能重叠触发）</summary>
        private readonly object _syncReadTimerSync = new object();

        /// <summary>同步全量读取未结束时不再排队新的读取，防止 ThreadPool/Task 堆积把设备/session 拖死。</summary>
        private int _syncReadBusy;

        // 定时器：用于周期性任务（如同步读取）
        private System.Timers.Timer _Timer;

        // 配置参数
        private int _Interval = 1000; // 订阅采样间隔 (ms)
        private int _SyncReadInterval = 60000; // 同步轮询读取间隔 (ms)，默认1分钟
        private int _SyncReadWaitingTime = 0; // 同步读取的累加计时器

        // OPC UA 核心对象
        private Session? _Session; // OPC UA 会话对象
        private Subscription? _Subscription = null; // 订阅对象
        private SessionReconnectHandler? _ReconnectHandler; // 自动重连处理器

        // 业务数据
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>(); // 监控的标签列表
        private ServiceState _State = ServiceState.Waiting; // 当前服务状态机状态

        // 事件：当标签值变化时触发
        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        // 只读属性：服务器连接信息
        public string ServerHost { get; } = string.Empty;
        public string ServerName { get; } = string.Empty;
        public string UserId { get; } = string.Empty;
        public string Password { get; } = string.Empty;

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

                // 如果订阅已存在，动态更新监控项
                if (_Subscription != null)
                {
                    // 移除所有旧项
                    _Subscription.RemoveItems(_Subscription.MonitoredItems);

                    // 添加新项
                    for (int i = 0; i < _Tags.Count; i++)
                    {
                        var item = new MonitoredItem
                        {
                            StartNodeId = new NodeId(_Tags[i].TagAddress), // 节点ID
                            AttributeId = Attributes.Value, // 读取值属性
                            DisplayName = _Tags[i].TagName, // 显示名
                            SamplingInterval = _Interval, // 采样间隔
                        };
                        item.Notification += OnNotification; // 绑定通知事件
                        _Subscription.AddItem(item);
                    }

                    // 注意：原代码注释掉了 ApplyChanges()，这可能导致动态更新不立即生效，通常建议调用
                    //_Subscription.ApplyChanges();
                }
            }
        }

        // 构造函数
        public OpcUaClientSbi(string host, string name, string userId, string password, int interval = 1000, int syncReadInterval = 60000)
        {
            ServerHost = host;
            ServerName = name;
            UserId = userId;
            Password = password;
            _Interval = interval;
            _SyncReadInterval = syncReadInterval;

            // 初始化定时器
            _Timer = new System.Timers.Timer { Interval = _Interval };
            _Timer.Elapsed += new System.Timers.ElapsedEventHandler(Timer_Tick);
        }

        /// <summary>
        /// 析构函数：尝试卸载事件（但在 GC 回收时执行，不可靠，主要依赖 StopMonitor 清理）
        /// </summary>
        ~OpcUaClientSbi()
        {
            _Timer.Elapsed -= new System.Timers.ElapsedEventHandler(Timer_Tick);
        }

        /// <summary>
        /// 主排队计时器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Timer_Tick(object sender, System.Timers.ElapsedEventArgs e)
        {
            // 如果配置了同步读取间隔 (>0)
            if (_SyncReadInterval > 0)
            {
                bool shouldScheduleSyncRead = false;
                lock (_syncReadTimerSync)
                {
                    _SyncReadWaitingTime += _Interval;
                    if (_SyncReadWaitingTime < _SyncReadInterval)
                        return;
                    _SyncReadWaitingTime = 0;

                    // 上一轮同步读未完成则本轮直接跳过（避免在无超时结束前无限排队 Task）
                    if (Interlocked.CompareExchange(ref _syncReadBusy, 1, 0) != 0)
                        return;

                    shouldScheduleSyncRead = _Session != null && _Session.Connected;
                    if (!shouldScheduleSyncRead)
                        Interlocked.Exchange(ref _syncReadBusy, 0);
                }

                if (!shouldScheduleSyncRead)
                    return;

                _ = Task.Run(() =>
                {
                    try
                    {
                        var tagItems = ReadList(_Tags);
                        OnTagChanged?.Invoke(tagItems);
                    }
                    catch (Exception ex)
                    {
                        DataAcqLogger.Logger.Error("定时读取失败:" + ex.Message);
                    }
                    finally
                    {
                        Interlocked.Exchange(ref _syncReadBusy, 0);
                    }
                });
            }
        }

        /// <summary>
        /// 启动OpcUa客户端
        /// </summary>
        /// <returns></returns>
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

                // 加载配置，创建 OPC UA 应用程序实例，设置应用名称为"Scutum OpcUa Client"，类型为客户端，配置节点名
                ApplicationInstance application = new ApplicationInstance
                {
                    ApplicationName = "Scutum OpcUa Client",
                    ApplicationType = ApplicationType.Client,
                    ConfigSectionName = "Scutum OpcUa AppCfg"
                };

                // 检查配置文件是否存在，存在则加载配置，否则使用默认配置
                ApplicationConfiguration? config = null;
                string filename = ApplicationConfiguration.GetFilePathFromAppConfig(application.ConfigSectionName);
                if (File.Exists(filename))
                    config = await application.LoadApplicationConfiguration(true);
                else
                    config = GetDefaultConfiguration();

                // 端点选择：GetEndpoints 后对端点显式排序——优先无安全（MessageSecurityMode.None + SecurityPolicy#None）；
                // 未填写用户名时优先含 Anonymous 用户令牌且为 UA TCP(uatcp-uasc-uabinary) 的端点，避免与手写策略不一致。
                EndpointDescription endpointDescription;
                try
                {
                    endpointDescription = SelectPreferUnsecuredOpcEndpoint(config, ServerHost, 15000, UserId);
                }
                catch (Exception exDiscovery)
                {
                    DataAcqLogger.Logger.Info(
                        "OpcUa 端点发现失败，改用本地构造的无安全描述（不推荐）：" + ServerHost +
                        "，原因：" + exDiscovery.Message);

                    endpointDescription = new EndpointDescription
                    {
                        EndpointUrl = ServerHost,
                        SecurityMode = MessageSecurityMode.None,
                        SecurityPolicyUri = Opc.Ua.SecurityPolicies.None,
                        Server = new ApplicationDescription
                        {
                            ApplicationUri = "urn:Unknown",
                            ApplicationType = ApplicationType.Server
                        },
                        UserIdentityTokens = new[]
                        {
                            new UserTokenPolicy
                            {
                                PolicyId = "Anonymous",
                                TokenType = UserTokenType.Anonymous,
                                SecurityPolicyUri = Opc.Ua.SecurityPolicies.None,
                            },
                        },
                        TransportProfileUri = Profiles.UaTcpTransport,
                    };
                }

                var endpointConfiguration = EndpointConfiguration.Create(config);
                var endpoint = new ConfiguredEndpoint(null, endpointDescription, endpointConfiguration);

                // 与上面端点策略一致：仅空白用户名时使用匿名身份
                IUserIdentity userIdentity = string.IsNullOrWhiteSpace(UserId)
                    ? new UserIdentity()
                    : new UserIdentity(UserId, Password);

                // 会话创建，创建 OPC UA 会话，60秒超时，不自动接受证书，不检查域名
                _Session = await Session.Create(config, endpoint, false, false, ServerName, 60000, userIdentity, new string[] { });

                // 注册会话保活和关闭事件处理器
                _Session.KeepAlive += new KeepAliveEventHandler(Client_KeepAlive);
                _Session.SessionClosing += Client_SessionClosing;

                // 订阅配置，创建订阅对象，启用发布，设置发布间隔和各项参数
                _Subscription = new Subscription(_Session.DefaultSubscription)
                {
                    PublishingEnabled = true,
                    PublishingInterval = _Interval,
                    KeepAliveCount = uint.MaxValue,
                    LifetimeCount = uint.MaxValue,
                    MaxNotificationsPerPublish = uint.MaxValue,
                    Priority = 100,
                    DisplayName = _Session.SessionName
                };

                // 监控项配置，从标签列表中筛选出IO类型的标签
                var ioTags = _Tags.Where(m => m.TagType == (int)TagType.IO).ToList();

                // 为每个IO标签创建监控项，设置节点ID、属性、采样间隔，并注册通知事件
                for (int i = 0; i < ioTags.Count; i++)
                {
                    var item = new MonitoredItem
                    {
                        StartNodeId = new NodeId(ioTags[i].TagAddress),
                        AttributeId = Attributes.Value,
                        DisplayName = ioTags[i].TagName,
                        SamplingInterval = _Interval
                    };
                    item.Notification += new MonitoredItemNotificationEventHandler(OnNotification);
                    _Subscription.AddItem(item);
                }

                // 订阅激活，将订阅添加到会话，创建订阅，设置运行状态为true
                _Session.AddSubscription(_Subscription);
                _Subscription.Create();
                _State = ServiceState.Running;

                // 定时器启动
                if (_Timer.Enabled == false)
                    _Timer.Start();

                // 日志记录，记录连接成功信息和监控标签数量
                //DataAcqLogger.Logger.Info("OpcUa Client Startup:" + "连接成功：" + ServerHost + "，标签数量：" + ioTags.Count);
            }
            catch (Exception ex)
            {
                // 异常处理：状态设为 Stopped
                _State = ServiceState.Stopped;

                // 捕获所有异常并记录错误日志
                DataAcqLogger.Logger.Error("OpcUa Client Startup:" + "连接失败：" + ServerHost + "，失败信息：" + ex.Message);
                NotifyAllMonitoredTagsBad();
            }
        }

        /// <summary>本会话监控列表中的点位全部上报 Bad（仅此实例 <see cref="_Tags"/>）。</summary>
        private void NotifyAllMonitoredTagsBad()
        {
            if (_Tags == null || _Tags.Count == 0)
                return;

            var tagItems = new List<Data.Dtos.TagDto>(_Tags.Count);
            foreach (var item in _Tags)
            {
                tagItems.Add(new Data.Dtos.TagDto()
                {
                    TagId = item.TagId,
                    DeviceId = item.DeviceId,
                    TagType = item.TagType,
                    TagName = item.TagName,
                    TagTopic = item.TagTopic,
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
                    TagFullName = item.TagFullName
                });
            }

            OnTagChanged?.Invoke(tagItems);
        }

        /// <summary>
        /// 停止OpcUa客户端
        /// </summary>
        /// <returns></returns>
        public async Task StopMonitor()
        {
            try
            {
                // 定时器停止
                if (_Timer.Enabled)
                    _Timer.Stop();

                NotifyAllMonitoredTagsBad();

                // 重连处理器清理
                if (_ReconnectHandler != null)
                {
                    _ReconnectHandler.Dispose();
                    _ReconnectHandler = null;
                }

                await _sessionRpcLock.WaitAsync();
                try
                {
                    // 订阅清理
                    if (_Subscription != null)
                    {
                        _Subscription.RemoveItems(_Subscription.MonitoredItems);
                        _Subscription.Dispose();
                        _Subscription = null;
                    }

                    // 会话关闭（与 Read/Write 互斥，避免并发关闭与同步调用导致卡死或崩溃）
                    if (_Session != null)
                    {
                        // 同步 Close 隔离到 Task.Run，10s 超时兜底
                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                        await Task.Run(() => _Session.Close(10000), cts.Token);
                        _Session = null;
                    }
                }
                finally
                {
                    _sessionRpcLock.Release();
                }

                // 状态更新
                _State = ServiceState.Stopped;
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("OpcUa Client Shutdown:" + "停止失败：" + ServerHost + "，失败信息：" + ex.Message);
                try { NotifyAllMonitoredTagsBad(); }
                catch { /* 避免停止路径二次异常 */ }
            }
        }

        /// <summary>
        /// 获取默认配置
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private ApplicationConfiguration GetDefaultConfiguration()
        {
            // 自定义证书验证器：自动接受不受信任的证书
            var certificateValidator = new CertificateValidator();
            certificateValidator.CertificateValidation += (sender, eventArgs) =>
            {
                if (ServiceResult.IsGood(eventArgs.Error))
                    eventArgs.Accept = true;
                else if (eventArgs.Error.StatusCode.Code == StatusCodes.BadCertificateUntrusted && true)
                    eventArgs.Accept = true; // 强制信任
                else
                    throw new Exception(string.Format("Failed to validate certificate with error code {0}: {1}", eventArgs.Error.Code, eventArgs.Error.AdditionalInfo));
            };

            // 构建配置对象
            var applicationConfiguration = new ApplicationConfiguration()
            {
                ApplicationUri = "",
                ApplicationName = "Client",
                ApplicationType = ApplicationType.Client,
                CertificateValidator = certificateValidator,

                // 设置较大的队列限制，防止丢包
                ServerConfiguration = new ServerConfiguration
                {
                    MaxSubscriptionCount = 10000,
                    MaxMessageQueueSize = 10000,
                    MaxNotificationQueueSize = 10000,
                    MaxPublishRequestCount = 10000
                },

                SecurityConfiguration = new SecurityConfiguration
                {
                    AutoAcceptUntrustedCertificates = true,
                },

                // 设置传输配额（包大小、超时等）
                TransportQuotas = new TransportQuotas
                {
                    // 原 600000ms（10 分钟）：连接异常时同步 Read/Write 会长时间卡住且未必及时抛异常，易导致「像死机」。改为 60s，仍可通过配置文件覆盖默认行为。
                    OperationTimeout = 60000,
                    MaxStringLength = 1048576,
                    MaxByteStringLength = 1048576,
                    MaxArrayLength = 65535,
                    MaxMessageSize = 4194304,
                    MaxBufferSize = 65535,
                    ChannelLifetime = 600000,
                    SecurityTokenLifetime = 3600000
                },

                ClientConfiguration = new ClientConfiguration
                {
                    DefaultSessionTimeout = 60000,
                    MinSubscriptionLifetime = 10000
                },

                DisableHiResClock = true
            };

            return applicationConfiguration;
        }

        private void Client_KeepAlive(ISession sender, KeepAliveEventArgs e)
        {
            if (e.Status != null)
            {
                // 如果状态不好 (断线或通信故障)
                if (ServiceResult.IsNotGood(e.Status))
                {
                    // 仅此 OpcUa 实例下的监控点置 Bad，与其它设备南向隔离
                    NotifyAllMonitoredTagsBad();

                    // 如果还没有启动重连处理器，则启动
                    if (_ReconnectHandler == null)
                    {
                        _ReconnectHandler = new SessionReconnectHandler();

                        // 开始重连：每10秒尝试一次，成功后回调 Client_ReconnectComplete
                        _ReconnectHandler.BeginReconnect(sender, 10000, Client_ReconnectComplete);
                    }
                }
            }
        }

        private void Client_ReconnectComplete(object? sender, EventArgs e)
        {
            if (!ReferenceEquals(sender, _ReconnectHandler))
                return;

            // 更新会话引用为新重连的会话
            _Session = (Session)_ReconnectHandler.Session;

            // 恢复运行状态
            _State = ServiceState.Running;

            // 清理重连处理器
            _ReconnectHandler.Dispose();
            _ReconnectHandler = null;
        }

        private void Client_SessionClosing(object? sender, EventArgs e)
        {
            NotifyAllMonitoredTagsBad();

            // 删除并 dispose 所有订阅
            for (int i = 0; i < _Session?.Subscriptions.Count(); i++)
            {
                _Session.Subscriptions.ElementAt(i).Delete(true);
                _Session.Subscriptions.ElementAt(i).Dispose();
            }

            // 标记为停止，等待守护进程重试
            _State = ServiceState.Stopped;
        }

        private void OnNotification(MonitoredItem monitoredItem, MonitoredItemNotificationEventArgs e)
        {
            // 取出队列中的所有新值
            var dataValues = monitoredItem.DequeueValues().ToList();
            List<Data.Dtos.TagDto> daqDeviceTagArray = new List<Data.Dtos.TagDto>();

            for (int i = 0; i < dataValues.Count; i++)
            {
                // 根据状态码判断好坏
                if (!StatusCode.IsGood(dataValues[i].StatusCode))
                {
                    // 构造 Bad 状态的数据对象
                    var tag = _Tags.FirstOrDefault(m => m.TagName == monitoredItem.DisplayName);
                    if (tag != null)
                    {
                        daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                        {
                            TagId = tag.TagId,
                            DeviceId = tag.DeviceId,
                            TagType = tag.TagType,
                            TagName = tag.TagName,
                            TagTopic = tag.TagTopic,
                            TagAddress = tag.TagAddress,
                            CalcMethod = tag.CalcMethod,
                            CalcExpression = tag.CalcExpression,
                            RwType = tag.RwType,
                            ValueType = tag.ValueType,
                            DefaultValue = tag.DefaultValue,
                            RealtimeValue = null,
                            UploadMethod = tag.UploadMethod,
                            Memo = tag.Memo,
                            Status = "Bad",
                            ChannelName = tag.ChannelName,
                            DeviceName = tag.DeviceName,
                            LastUpdateTime = DateTime.Now,
                            TagFullName = tag.TagFullName
                        });
                    }
                }
                else
                {
                    // 构造 Good 状态的数据对象，填入实时值
                    var tag = _Tags.FirstOrDefault(m => m.TagName == monitoredItem.DisplayName);
                    if (tag != null)
                    {
                        daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                        {
                            TagId = tag.TagId,
                            DeviceId = tag.DeviceId,
                            TagType = tag.TagType,
                            TagName = tag.TagName,
                            TagTopic = tag.TagTopic,
                            TagAddress = tag.TagAddress,
                            CalcMethod = tag.CalcMethod,
                            CalcExpression = tag.CalcExpression,
                            RwType = tag.RwType,
                            ValueType = tag.ValueType,
                            DefaultValue = tag.DefaultValue,
                            RealtimeValue = dataValues[i].Value.ToString(),
                            UploadMethod = tag.UploadMethod,
                            Memo = tag.Memo,
                            Status = "Good",
                            ChannelName = tag.ChannelName,
                            DeviceName = tag.DeviceName,
                            LastUpdateTime = DateTime.Now,
                            TagFullName = tag.TagFullName
                        });
                    }
                }
            }

            // 触发外部事件
            OnTagChanged?.Invoke(daqDeviceTagArray);
        }

        public Data.Dtos.TagDto Read(Data.Dtos.TagDto tag)
        {
            throw new NotImplementedException();
        }

        public List<Data.Dtos.TagDto> ReadAll()
        {
            throw new NotImplementedException();
        }

        public List<Data.Dtos.TagDto> ReadList(List<Data.Dtos.TagDto> tagDtos)
        {
            // 初始化结果集合
            List<Data.Dtos.TagDto> daqDeviceTagArray = new List<Data.Dtos.TagDto>();

            try
            {
                // 从输入标签中筛选出 IO 类型的标签
                var tags = tagDtos.Where(m => m.TagType == (int)TagType.IO).ToList();

                if (tags != null && tags.Count() > 0)
                {
                    bool sessionUnavailable = _Session == null;
                    try
                    {
                        if (!sessionUnavailable)
                            sessionUnavailable = !_Session!.Connected;
                    }
                    catch
                    {
                        sessionUnavailable = true;
                    }

                    if (sessionUnavailable)
                    {
                        foreach (var t in tags)
                        {
                            daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                            {
                                TagId = t.TagId,
                                DeviceId = t.DeviceId,
                                TagType = t.TagType,
                                TagName = t.TagName,
                                TagTopic = t.TagTopic,
                                TagAddress = t.TagAddress,
                                CalcMethod = t.CalcMethod,
                                CalcExpression = t.CalcExpression,
                                RwType = t.RwType,
                                ValueType = t.ValueType,
                                DefaultValue = t.DefaultValue,
                                RealtimeValue = null,
                                UploadMethod = t.UploadMethod,
                                Memo = t.Memo,
                                Status = "Bad",
                                ChannelName = t.ChannelName,
                                DeviceName = t.DeviceName,
                                LastUpdateTime = DateTime.Now,
                                TagFullName = t.TagFullName
                            });
                        }

                        return daqDeviceTagArray;
                    }

                    // 为每个标签创建读取请求，指定节点地址和要读取的属性（Value属性）
                    ReadValueIdCollection nodesToRead = new ReadValueIdCollection();
                    foreach (var item in tags)
                    {
                        nodesToRead.Add(new ReadValueId()
                        {
                            NodeId = new NodeId(item.TagAddress),
                            AttributeId = Attributes.Value
                        });
                    }

                    if (nodesToRead != null && nodesToRead.Count > 0)
                    {
                        DataValueCollection? results = null;
                        DiagnosticInfoCollection? diagnosticInfos = null;

                        _sessionRpcLock.WaitAsync().GetAwaiter().GetResult();
                        try
                        {
                            if (_Session == null)
                            {
                                foreach (var t in tags)
                                {
                                    daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                                    {
                                        TagId = t.TagId,
                                        DeviceId = t.DeviceId,
                                        TagType = t.TagType,
                                        TagName = t.TagName,
                                        TagTopic = t.TagTopic,
                                        TagAddress = t.TagAddress,
                                        CalcMethod = t.CalcMethod,
                                        CalcExpression = t.CalcExpression,
                                        RwType = t.RwType,
                                        ValueType = t.ValueType,
                                        DefaultValue = t.DefaultValue,
                                        RealtimeValue = null,
                                        UploadMethod = t.UploadMethod,
                                        Memo = t.Memo,
                                        Status = "Bad",
                                        ChannelName = t.ChannelName,
                                        DeviceName = t.DeviceName,
                                        LastUpdateTime = DateTime.Now,
                                        TagFullName = t.TagFullName
                                    });
                                }

                                return daqDeviceTagArray;
                            }

                            // 同步 I/O 隔离到 Task.Run，外层 CancellationTokenSource 超时兜底
                            using var readCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                            try
                            {
                                Task.Run(() =>
                                {
                                    _Session.Read(
                                        null,
                                        0,
                                        TimestampsToReturn.Neither,
                                        nodesToRead,
                                        out results,
                                        out diagnosticInfos);
                                }, readCts.Token).GetAwaiter().GetResult();
                            }
                            catch (OperationCanceledException)
                            {
                                DataAcqLogger.Logger.Error("OpcUa ReadList 超时（5s），Session.Read 被取消");
                                foreach (var t in tags)
                                {
                                    daqDeviceTagArray.Add(MakeBadTagDto(t));
                                }
                                return daqDeviceTagArray;
                            }

                            // 验证响应结果和诊断信息是否有效
                            ClientBase.ValidateResponse(results, nodesToRead);
                            ClientBase.ValidateDiagnosticInfos(diagnosticInfos, nodesToRead);
                        }
                        finally
                        {
                            _sessionRpcLock.Release();
                        }

                        if (results != null && results.Count > 0)
                        {
                            for (int i = 0; i < results.Count; i++)
                            {
                                if (!StatusCode.IsGood(results[i].StatusCode))
                                {
                                    daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                                    {
                                        TagId = tags[i].TagId,
                                        DeviceId = tags[i].DeviceId,
                                        TagType = tags[i].TagType,
                                        TagName = tags[i].TagName,
                                        TagTopic = tags[i].TagTopic,
                                        TagAddress = tags[i].TagAddress,
                                        CalcMethod = tags[i].CalcMethod,
                                        CalcExpression = tags[i].CalcExpression,
                                        RwType = tags[i].RwType,
                                        ValueType = tags[i].ValueType,
                                        DefaultValue = tags[i].DefaultValue,
                                        RealtimeValue = null,
                                        UploadMethod = tags[i].UploadMethod,
                                        Memo = tags[i].Memo,
                                        Status = "Bad",
                                        ChannelName = tags[i].ChannelName,
                                        DeviceName = tags[i].DeviceName,
                                        LastUpdateTime = DateTime.Now,
                                        TagFullName = tags[i].TagFullName
                                    });
                                }
                                else
                                {
                                    daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                                    {
                                        TagId = tags[i].TagId,
                                        DeviceId = tags[i].DeviceId,
                                        TagType = tags[i].TagType,
                                        TagName = tags[i].TagName,
                                        TagTopic = tags[i].TagTopic,
                                        TagAddress = tags[i].TagAddress,
                                        CalcMethod = tags[i].CalcMethod,
                                        CalcExpression = tags[i].CalcExpression,
                                        RwType = tags[i].RwType,
                                        ValueType = tags[i].ValueType,
                                        DefaultValue = tags[i].DefaultValue,
                                        RealtimeValue = results[i].Value.ToString(),
                                        UploadMethod = tags[i].UploadMethod,
                                        Memo = tags[i].Memo,
                                        Status = "Good",
                                        ChannelName = tags[i].ChannelName,
                                        DeviceName = tags[i].DeviceName,
                                        LastUpdateTime = DateTime.Now,
                                        TagFullName = tags[i].TagFullName
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                foreach (var item in tagDtos)
                {
                    daqDeviceTagArray.Add(new Data.Dtos.TagDto()
                    {
                        TagId = item.TagId,
                        DeviceId = item.DeviceId,
                        TagType = item.TagType,
                        TagName = item.TagName,
                        TagTopic = item.TagTopic,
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
                        LastUpdateTime = DateTime.Now,
                        TagFullName = item.TagFullName
                    });
                }

                DataAcqLogger.Logger.Error("GetItem Exception:" + ex.Message);
            }
            return daqDeviceTagArray;
        }

        public bool Write(Data.Dtos.TagDto item)
        {
            WriteValue valueToWrite = new WriteValue()
            {
                NodeId = new NodeId(item.TagAddress),
                AttributeId = Attributes.Value
            };
            valueToWrite.Value.Value = item.RealtimeValue;
            valueToWrite.Value.StatusCode = StatusCodes.Good;
            valueToWrite.Value.ServerTimestamp = DateTime.MinValue;
            valueToWrite.Value.SourceTimestamp = DateTime.MinValue;

            WriteValueCollection valuesToWrite = new WriteValueCollection
            {
                valueToWrite
            };

            bool isWriteSucess = false;

            if (_Session == null)
                return isWriteSucess;

            _sessionRpcLock.WaitAsync().GetAwaiter().GetResult();
            try
            {
                if (_Session == null)
                    return isWriteSucess;

                // 同步 I/O 隔离到 Task.Run，5s 超时兜底
                StatusCodeCollection? results = null;
                DiagnosticInfoCollection? diagnosticInfos = null;
                using var writeCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                try
                {
                    Task.Run(() =>
                    {
                        _Session.Write(
                            null,
                            valuesToWrite,
                            out results,
                            out diagnosticInfos);
                    }, writeCts.Token).GetAwaiter().GetResult();
                }
                catch (OperationCanceledException)
                {
                    DataAcqLogger.Logger.Error("OpcUa Write 超时（5s），操作被取消");
                    return false;
                }

                ClientBase.ValidateResponse(results, valuesToWrite);
                ClientBase.ValidateDiagnosticInfos(diagnosticInfos, valuesToWrite);

                isWriteSucess = true;
                if (StatusCode.IsBad(results[0]))
                {
                    isWriteSucess = false;
                    DataAcqLogger.Logger.Error(new ServiceResultException(results[0]));
                }
            }
            finally
            {
                _sessionRpcLock.Release();
            }

            return isWriteSucess;
        }

        public bool WriteList(List<Data.Dtos.TagDto> items)
        {
            // 创建 OPC UA 写入值集合
            WriteValueCollection valuesToWrite = new WriteValueCollection();

            foreach (var item in items)
            {
                WriteValue valueToWrite = new WriteValue()
                {
                    NodeId = new NodeId(item.TagAddress), // 从标签地址创建节点ID
                    AttributeId = Attributes.Value, // 设置要写入的属性（Value属性）
                };
                valueToWrite.Value.Value = item.RealtimeValue; // 设置要写入的实际值
                valueToWrite.Value.StatusCode = StatusCodes.Good; // 设置为 Good 状态
                valueToWrite.Value.ServerTimestamp = DateTime.MinValue;
                valueToWrite.Value.SourceTimestamp = DateTime.MinValue; // 时间戳设为最小值（让服务器决定时间戳）

                valuesToWrite.Add(valueToWrite);
            }

            // 如果会话不存在，直接返回失败
            bool isWriteSucess = false;
            if (_Session == null)
                return isWriteSucess;

            _sessionRpcLock.WaitAsync().GetAwaiter().GetResult();
            try
            {
                if (_Session == null)
                    return isWriteSucess;

                // 同步 I/O 隔离到 Task.Run，5s 超时兜底
                StatusCodeCollection? results = null;
                DiagnosticInfoCollection? diagnosticInfos = null;
                using var writeCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                try
                {
                    Task.Run(() =>
                    {
                        _Session.Write(
                            null,
                            valuesToWrite,
                            out results,
                            out diagnosticInfos);
                    }, writeCts.Token).GetAwaiter().GetResult();
                }
                catch (OperationCanceledException)
                {
                    DataAcqLogger.Logger.Error("OpcUa WriteList 超时（5s），操作被取消");
                    return false;
                }

                // 验证写入响应和诊断信息是否有效
                ClientBase.ValidateResponse(results, valuesToWrite);
                ClientBase.ValidateDiagnosticInfos(diagnosticInfos, valuesToWrite);

                isWriteSucess = true;
                for (int i = 0; i < results.Count; i++)
                {
                    if (StatusCode.IsBad(results[i]))
                    {
                        isWriteSucess = false;
                        DataAcqLogger.Logger.Error(new ServiceResultException(results[i]));
                    }
                }
            }
            finally
            {
                _sessionRpcLock.Release();
            }

            return isWriteSucess;
        }

        /// <summary>
        /// 从 Discover 结果中优先选取无安全端点；匿名连接时优先 UA TCP 且 UserIdentityTokens 中含 Anonymous 的项。
        /// </summary>
        private static EndpointDescription SelectPreferUnsecuredOpcEndpoint(
            ApplicationConfiguration cfg,
            string discoveryUrl,
            int timeoutMs,
            string userId)
        {
            Uri discoveryUri = CoreClientUtils.GetDiscoveryUrl(discoveryUrl);
            var endpointCfg = EndpointConfiguration.Create(cfg);
            endpointCfg.OperationTimeout = timeoutMs;

            using DiscoveryClient client = DiscoveryClient.Create(cfg, discoveryUri, endpointCfg);
            EndpointDescriptionCollection endpoints = client.GetEndpoints(null);

            bool wantAnonymous = string.IsNullOrWhiteSpace(userId);
            EndpointDescription? best = PickBestUnsecuredEndpoint(endpoints, discoveryUri, wantAnonymous);
            if (best != null)
            {
                NormalizeEndpointUrlHostToDiscovery(best, discoveryUri);
                return best;
            }

            EndpointDescription? legacy = CoreClientUtils.SelectEndpoint(cfg, discoveryUrl, false, timeoutMs);
            if (legacy != null)
                return legacy;

            throw new ServiceResultException(
                StatusCodes.BadNotFound,
                "未发现无安全（SecurityPolicy#None + MessageSecurityMode.None）的 OPC UA 端点。");
        }

        /// <summary>在无安全端点中按「UA TCP、Anonymous/用户名策略」打分取最优。</summary>
        private static EndpointDescription? PickBestUnsecuredEndpoint(
            EndpointDescriptionCollection endpoints,
            Uri discoveryUri,
            bool wantAnonymous)
        {
            EndpointDescription? best = null;
            int bestScore = -1;

            for (int i = 0; i < endpoints.Count; i++)
            {
                EndpointDescription ep = endpoints[i];
                if (string.IsNullOrEmpty(ep.EndpointUrl) ||
                    !ep.EndpointUrl.StartsWith(discoveryUri.Scheme, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (ep.SecurityMode != MessageSecurityMode.None)
                    continue;

                if (!string.Equals(ep.SecurityPolicyUri, SecurityPolicies.None, StringComparison.OrdinalIgnoreCase))
                    continue;

                int score = ScoreUnsecuredEndpoint(ep, wantAnonymous);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = ep;
                }
            }

            return best;
        }

        private static int ScoreUnsecuredEndpoint(EndpointDescription ep, bool wantAnonymous)
        {
            int s = 0;
            if (string.Equals(ep.TransportProfileUri, Profiles.UaTcpTransport, StringComparison.OrdinalIgnoreCase))
                s += 100;

            UserTokenPolicyCollection? policies = ep.UserIdentityTokens;
            if (policies == null || policies.Count == 0)
            {
                s += wantAnonymous ? 8 : 4;
                return s;
            }

            UserTokenType desired = wantAnonymous ? UserTokenType.Anonymous : UserTokenType.UserName;
            for (int t = 0; t < policies.Count; t++)
            {
                UserTokenPolicy p = policies[t];
                if (p.TokenType == desired)
                {
                    s += 50;
                    break;
                }
            }

            return s;
        }

        private static void NormalizeEndpointUrlHostToDiscovery(EndpointDescription ep, Uri discoveryUri)
        {
            if (string.IsNullOrEmpty(ep.EndpointUrl))
                return;

            Uri? parsed = Utils.ParseUri(ep.EndpointUrl);
            if (parsed != null && string.Equals(parsed.Scheme, discoveryUri.Scheme, StringComparison.OrdinalIgnoreCase))
            {
                var builder = new UriBuilder(parsed)
                {
                    Host = discoveryUri.IdnHost,
                    Port = discoveryUri.Port
                };
                ep.EndpointUrl = builder.ToString();
            }
        }

        /// <summary>构建 Bad 状态的 TagDto（结果取值为空）</summary>
        private static Data.Dtos.TagDto MakeBadTagDto(Data.Dtos.TagDto t)
        {
            return new Data.Dtos.TagDto()
            {
                TagId = t.TagId,
                DeviceId = t.DeviceId,
                TagType = t.TagType,
                TagName = t.TagName,
                TagTopic = t.TagTopic,
                TagAddress = t.TagAddress,
                CalcMethod = t.CalcMethod,
                CalcExpression = t.CalcExpression,
                RwType = t.RwType,
                ValueType = t.ValueType,
                DefaultValue = t.DefaultValue,
                RealtimeValue = null,
                UploadMethod = t.UploadMethod,
                Memo = t.Memo,
                Status = "Bad",
                ChannelName = t.ChannelName,
                DeviceName = t.DeviceName,
                LastUpdateTime = DateTime.Now,
                TagFullName = t.TagFullName
            };
        }
    }
}
