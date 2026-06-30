using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json.Linq;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using System.Collections.Generic;
using System.Text;

namespace Scutum.IIoT.SouthboundInterface
{
    public class MqttClientSbi : ISouthboundInterface
    {
        private IMqttClient? _MqttClient = null;
        private string _ServerIP = "127.0.0.1";
        private int _Port = 1883;
        private string _UserName = "admin";
        private string _Password = "admin";
        private string _TopicName = string.Empty;  //????
        private ServiceState _State = ServiceState.Waiting;
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>();   //????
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
        public ServiceState CurrentState { get => _State; set => _State = value; }

        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        public MqttClientSbi(string host, int port, string topicName, List<Data.Dtos.TagDto> daqDeviceTags, string username, string password)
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
                        $"MqttDataSubscriptionServer Start 超时未成连: {_ServerIP}:{_Port}, 主题 {_TopicName}（已放弃，请检查网络/Broker）。");
                    return;
                }

                _State = ServiceState.Running;
                DataAcqLogger.Logger.Info("?MqttDataSubscriptionServer?Start");
            }
            catch (Exception ex)
            {
                _State = ServiceState.Stopped;
                DataAcqLogger.Logger.Error("?MqttDataSubscriptionServer?Start Exception", ex);
            }
        }

        private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            _State = ServiceState.Stopped;
            return Task.CompletedTask;
        }

        private Task OnConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            DataAcqLogger.Logger.Info("?MqttDataSubscriptionServer?Connected");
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
                DataAcqLogger.Logger.Info("?MqttDataSubscriptionServer?Stop");
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("?MqttDataSubscriptionServer?Stop Exception", ex);
            }
        }

        /// <summary>
        /// ????????????????
        /// </summary>
        /// <param name="e"></param>
        private Task OnSubscriberMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            string topic = e.ApplicationMessage.Topic;
            string jsonText = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
            var tagItems = new List<Data.Dtos.TagDto>();
            var result = JObject.Parse(jsonText);//todo ???

            //??topic??????????????
            if (topic.StartsWith("LG"))
            {
                if (result != null)
                {
                    var id = "";
                    try
                    {
                        if (result.ContainsKey("ID"))
                        {
                            id = result?["ID"]?.ToString();
                        }
                        else
                        {
                            id = result?["id"]?.ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        //GlobalVariable.Instance.JobLogger.Error("?MqttDataSubscriptionServer?Response Exception", ex);
                    }
                    if (!string.IsNullOrEmpty(id))
                    {
                        //var daqDeviceTags = _Tags.Where(e => e.Device.DeviceSn == id).ToList();
                        //foreach (var item in daqDeviceTags)
                        //{
                        //    if (result?["Data"]?[item.TagAddress] == null)
                        //        continue;

                        //    var tagItem = new Data.Dtos.TagDto
                        //    {
                        //        TagId = item.TagId,
                        //        DeviceId = item.DeviceId,
                        //        TagType = item.TagType,
                        //        TagName = item.TagName,
                        //        TagTopic = item.TagTopic,
                        //        TagAddress = item.TagAddress,
                        //        CalcMethod = item.CalcMethod,
                        //        CalcExpression = item.CalcExpression,
                        //        RwType = item.RwType,
                        //        ValueType = item.ValueType,
                        //        DefaultValue = item.DefaultValue,
                        //        RealtimeValue = result["Data"]?[item.TagAddress]?.ToString(),
                        //        UploadMethod = item.UploadMethod,
                        //        Memo = item.Memo
                        //    };
                        //    tagItems.Add(tagItem);
                        //}
                    }
                }
            }
            else if (topic.StartsWith("ELink"))
            {
                if (result != null)
                {
                    //var id = result?["devId"]?.ToString();

                    //if (!string.IsNullOrEmpty(id))
                    //{
                    //    var daqDeviceTags = _Tags.Where(e => e.Device.DeviceSn == id).ToList();
                    //    foreach (var item in daqDeviceTags)
                    //    {
                    //        if (result?["Data"]?[item.TagAddress] == null)
                    //            continue;

                    //        var tagItem = new Data.Dtos.TagDto
                    //        {
                    //            TagId = item.TagId,
                    //            DeviceId = item.DeviceId,
                    //            TagType = item.TagType,
                    //            TagName = item.TagName,
                    //            TagTopic = item.TagTopic,
                    //            TagAddress = item.TagAddress,
                    //            CalcMethod = item.CalcMethod,
                    //            CalcExpression = item.CalcExpression,
                    //            RwType = item.RwType,
                    //            ValueType = item.ValueType,
                    //            DefaultValue = item.DefaultValue,
                    //            RealtimeValue = result["Data"]?[item.TagAddress]?.ToString(),
                    //            UploadMethod = item.UploadMethod,
                    //            Memo = item.Memo
                    //        };
                    //        tagItems.Add(tagItem);
                    //    }
                    //}
                }
            }
            else
            {
                var results = result?["d"]?.ToList();
                if (results != null)
                {
                    foreach (var item in _Tags)
                    {
                        foreach (var tag in results)
                        {
                            if (tag?["tag"]?.ToString() == item.TagAddress)
                            {
                                var tagItem = new Data.Dtos.TagDto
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
                                    RealtimeValue = tag["value"]?.ToString(),
                                    UploadMethod = item.UploadMethod,
                                    Memo = item.Memo
                                };
                                tagItems.Add(tagItem);
                            }
                        }
                    }
                }
            }

            if (tagItems.Count() > 0)
            {
                //????????
                OnTagChanged?.Invoke(tagItems);
            }

            return Task.CompletedTask;
        }

        Data.Dtos.TagDto ISouthboundInterface.Read(Data.Dtos.TagDto tag)
        {
            throw new NotImplementedException();
        }

        List<Data.Dtos.TagDto> ISouthboundInterface.ReadList(List<Data.Dtos.TagDto> tags)
        {
            throw new NotImplementedException();
        }

        bool ISouthboundInterface.Write(Data.Dtos.TagDto tag)
        {
            throw new NotImplementedException();
        }

        bool ISouthboundInterface.WriteList(List<Data.Dtos.TagDto> tags)
        {
            throw new NotImplementedException();
        }
    }
}
