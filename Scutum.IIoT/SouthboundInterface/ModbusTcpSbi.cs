using System.Net.Sockets;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IIoT.SouthboundInterface
{
    public class ModbusTcpSbi : ISouthboundInterface
    {
        public int Interval { get => _Interval; set => _Interval = value; }
        private int _Interval = 1000;
        public string ServerIP { get; set; } = string.Empty;
        public int ServerPort { get; set; } = 502;
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        private ServiceState _State = ServiceState.Waiting;
        public ServiceState CurrentState { get => _State; set => _State = value; }

        private Task? _Task = null;
        private readonly object _StateLock = new object();
        private bool _EndpointRegistered = false;
        private int _ConsecutiveConnectionFailureCount = 0;
        private int _ConsecutiveTimeoutCycles = 0;
        private const int MaxConsecutiveConnectionFailuresBeforeReconnect = 3;
        private const int MaxConsecutiveTimeoutCyclesBeforeInvalidate = 3;
        private const int MaxReadAttemptsOnTimeout = 3;
        private static readonly TimeSpan TagNoGoodLogInterval = TimeSpan.FromSeconds(30);
        private readonly Dictionary<int, TagReadHealthState> _tagHealthByTagId = new();
        private readonly Dictionary<byte, StationReadHealthState> _stationHealthByStation = new();
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>();

        private sealed class TagReadHealthState
        {
            public int ConsecutiveReadFailures;
            public DateTime LastSuccessfulReadUtc = DateTime.UtcNow;
        }

        private sealed class StationReadHealthState
        {
            public int ConsecutiveReadFailures;
            public DateTime LastSuccessfulReadUtc = DateTime.UtcNow;
        }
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
        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        public ModbusTcpSbi(string ip, int port, List<Data.Dtos.TagDto> tags, string userId, string password, int interval)
        {
            ServerIP = ip;
            ServerPort = port;
            _Tags = tags;
            UserId = userId;
            Password = password;
            Interval = interval;
        }

        ~ModbusTcpSbi()
        {

        }

        public void SetTags(List<Data.Dtos.TagDto> tags)
        {
            if (_State == ServiceState.Running)
            {
                StopMonitor();
                _Tags.Clear();
                _Tags.AddRange(tags);
                ResetReadHealthTrackers();
                StartMonitor();
            }
            else
            {
                _Tags.Clear();
                _Tags.AddRange(tags);
                ResetReadHealthTrackers();
            }
        }

        public List<Data.Dtos.TagDto> GetTags()
        {
            return _Tags;
        }

        public Task StartMonitor()
        {
            lock (_StateLock)
            {
                if (_State == ServiceState.Running || _State == ServiceState.Starting)
                {
                    return Task.CompletedTask;
                }

                _State = ServiceState.Starting;
                _ConsecutiveConnectionFailureCount = 0;
                _ConsecutiveTimeoutCycles = 0;
                ResetReadHealthTrackers();
                ModbusTcpEndpointRegistry.RegisterInstance(ServerIP, ServerPort);
                _EndpointRegistered = true;
                _Task = Task.Run(DoWork);
                _State = ServiceState.Running;
            }

            DataAcqLogger.Logger.Info("MoldbusTcpSubscriptionServer Start");
            return Task.CompletedTask;
        }

        public Task StopMonitor()
        {
            Task? worker;
            lock (_StateLock)
            {
                _State = ServiceState.Stopped;
                ReleaseEndpointRegistration();
                worker = _Task;
            }

            try
            {
                worker?.Wait(TimeSpan.FromSeconds(60));
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"MoldbusTcpSubscriptionServer Stop 等待采集线程结束时异常 IP:{ServerIP},Port:{ServerPort}:{ex.Message}");
            }

            lock (_StateLock)
            {
                _Task = null;
            }

            DataAcqLogger.Logger.Info("MoldbusTcpSubscriptionServer Stop");
            return Task.CompletedTask;
        }

        private void DoWork()
        {
            try
            {
                while (_State == ServiceState.Running)
                {
                    Thread.Sleep(_Interval);

                    if (_State != ServiceState.Running)
                    {
                        break;
                    }

                    var tagValues = new List<Data.Dtos.TagDto>();

                    foreach (var tag in _Tags)
                    {
                        tagValues.Add(new Data.Dtos.TagDto
                        {
                            TagId = tag.TagId,
                            DeviceId = tag.DeviceId,
                            TagTopic = tag.TagTopic,
                            TagType = tag.TagType,
                            TagName = tag.TagName,
                            TagFullName = tag.TagFullName,
                            TagAddress = tag.TagAddress,
                            CalcMethod = tag.CalcMethod,
                            CalcExpression = tag.CalcExpression,
                            ValueType = tag.ValueType,
                            RwType = tag.RwType,
                            RealtimeValue = null,
                            LastUpdateTime = DateTime.Now,
                            ChannelName = tag.ChannelName,
                            DeviceName = tag.DeviceName,
                            Status = "Bad",
                            UploadMethod = tag.UploadMethod,
                            Memo = tag.Memo
                        });
                    }

                    bool cycleHadStreamError = false;
                    bool cycleHadTimeout = false;
                    bool cycleHadAnyGood = false;
                    try
                    {
                        var endpointLock = ModbusTcpEndpointRegistry.GetSyncRoot(ServerIP, ServerPort);
                        lock (endpointLock)
                        {
                            if (!ModbusTcpEndpointRegistry.TryEnsureConnected(ServerIP, ServerPort, out var socket) ||
                                socket == null || !socket.Connected)
                            {
                                MarkConnectionFailure("ConnectFailed");
                            }
                            else
                            {
                                foreach (var tag in tagValues)
                                {
                                    if (_State != ServiceState.Running)
                                    {
                                        break;
                                    }

                                    try
                                    {
                                        var readOutcome = TryReadTag(socket, tag, out var tagCommunicationError, out var readFailureDetail);
                                        if (tagCommunicationError)
                                        {
                                            if (IsReceiveTimeoutDetail(readFailureDetail))
                                            {
                                                cycleHadTimeout = true;
                                            }
                                            else
                                            {
                                                cycleHadStreamError = true;
                                            }
                                        }

                                        if (readOutcome == TagReadOutcome.Good)
                                        {
                                            cycleHadAnyGood = true;
                                            var station = (byte)Convert.ToInt32(tag.TagTopic);
                                            MarkTagReadSuccess(tag.TagId, station);
                                        }
                                        else if (readOutcome == TagReadOutcome.ReadFailed)
                                        {
                                            var station = (byte)Convert.ToInt32(tag.TagTopic);
                                            MarkTagReadFailure(tag.TagId, station, "NoSuccessfulTagValue", readFailureDetail);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        if (IsStreamDesyncMessage(ex.Message))
                                        {
                                            cycleHadStreamError = true;
                                        }
                                        else
                                        {
                                            cycleHadTimeout = true;
                                        }

                                        var station = TryParseStation(tag.TagTopic);
                                        MarkTagReadFailure(tag.TagId, station, "TagReadException", ex.Message);
                                        DataAcqLogger.Logger.Error(string.Format("ModbusTcpDataServer IP:{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                                    }
                                }

                                HandleCycleConnectionHealth(cycleHadStreamError, cycleHadTimeout, cycleHadAnyGood);
                            }
                        }

                        OnTagChanged?.Invoke(tagValues);
                    }
                    catch (Exception ex)
                    {
                        DataAcqLogger.Logger.Error(string.Format("ModbusTcpDataServer IP:{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                        MarkConnectionFailure("CycleInvokeException");
                        InvalidateEndpointConnection("CycleInvokeException");
                        OnTagChanged?.Invoke(tagValues);
                    }
                }
            }
            finally
            {
                ReleaseEndpointRegistration();
                lock (_StateLock)
                {
                    if (_State != ServiceState.Stopped)
                    {
                        _State = ServiceState.Stopped;
                    }
                }
            }
        }

        private enum TagReadOutcome
        {
            Good,
            ReadFailed
        }

        private void ResetReadHealthTrackers()
        {
            _tagHealthByTagId.Clear();
            _stationHealthByStation.Clear();
            foreach (var tag in _Tags)
            {
                _tagHealthByTagId[tag.TagId] = new TagReadHealthState();
                var station = TryParseStation(tag.TagTopic);
                if (!_stationHealthByStation.ContainsKey(station))
                {
                    _stationHealthByStation[station] = new StationReadHealthState();
                }
            }
        }

        private static byte TryParseStation(string tagTopic)
        {
            try
            {
                return (byte)Convert.ToInt32(tagTopic);
            }
            catch
            {
                return 0;
            }
        }

        private void ReleaseEndpointRegistration()
        {
            if (!_EndpointRegistered)
            {
                return;
            }

            ModbusTcpEndpointRegistry.UnregisterInstance(ServerIP, ServerPort);
            _EndpointRegistered = false;
        }

        private void MarkConnectionSuccess()
        {
            _ConsecutiveConnectionFailureCount = 0;
        }

        private void MarkConnectionFailure(string reason)
        {
            _ConsecutiveConnectionFailureCount++;
            if (_ConsecutiveConnectionFailureCount < MaxConsecutiveConnectionFailuresBeforeReconnect)
            {
                return;
            }

            DataAcqLogger.Logger.Error(
                $"ModbusTcpDataServer TriggerReconnect IP:{ServerIP},Port:{ServerPort},Reason:{reason},ConsecutiveConnectionFail:{_ConsecutiveConnectionFailureCount}");
            ModbusTcpEndpointRegistry.CloseEndpoint(ServerIP, ServerPort);
            _ConsecutiveConnectionFailureCount = 0;
        }

        /// <summary>
        /// 协议流错位等硬错误：立即废弃连接；接收超时：连续多周期后再废弃，避免频繁 InvalidateEndpoint。
        /// </summary>
        private void HandleCycleConnectionHealth(bool cycleHadStreamError, bool cycleHadTimeout, bool cycleHadAnyGood)
        {
            if (cycleHadStreamError)
            {
                _ConsecutiveTimeoutCycles = 0;
                InvalidateEndpointConnection("StreamError");
                return;
            }

            if (cycleHadTimeout)
            {
                _ConsecutiveTimeoutCycles++;
                if (_ConsecutiveTimeoutCycles >= MaxConsecutiveTimeoutCyclesBeforeInvalidate)
                {
                    InvalidateEndpointConnection($"RepeatedTimeout,Cycles:{_ConsecutiveTimeoutCycles}");
                }

                return;
            }

            if (cycleHadAnyGood)
            {
                _ConsecutiveTimeoutCycles = 0;
                MarkConnectionSuccess();
            }
        }

        private void InvalidateEndpointConnection(string reason)
        {
            DataAcqLogger.Logger.Error(
                $"ModbusTcpDataServer InvalidateEndpoint IP:{ServerIP},Port:{ServerPort},Reason:{reason}");
            ModbusTcpEndpointRegistry.CloseEndpoint(ServerIP, ServerPort);
            _ConsecutiveConnectionFailureCount = 0;
            _ConsecutiveTimeoutCycles = 0;
        }

        private static bool IsReceiveTimeoutDetail(string? detail)
        {
            return !string.IsNullOrEmpty(detail)
                && detail.Contains("TimedOut", StringComparison.OrdinalIgnoreCase);
        }

        private void MarkTagReadSuccess(int tagId, byte station)
        {
            if (_tagHealthByTagId.TryGetValue(tagId, out var tagHealth))
            {
                tagHealth.ConsecutiveReadFailures = 0;
                tagHealth.LastSuccessfulReadUtc = DateTime.UtcNow;
            }

            if (_stationHealthByStation.TryGetValue(station, out var stationHealth))
            {
                stationHealth.ConsecutiveReadFailures = 0;
                stationHealth.LastSuccessfulReadUtc = DateTime.UtcNow;
            }
        }

        private void MarkTagReadFailure(int tagId, byte station, string reason, string? detail = null)
        {
            var now = DateTime.UtcNow;
            var detailSuffix = string.IsNullOrWhiteSpace(detail) ? "" : $",Detail:{detail}";

            if (_tagHealthByTagId.TryGetValue(tagId, out var tagHealth))
            {
                tagHealth.ConsecutiveReadFailures++;
                if ((now - tagHealth.LastSuccessfulReadUtc) >= TagNoGoodLogInterval)
                {
                    DataAcqLogger.Logger.Warn(
                        $"ModbusTcpDataServer TagNoGood IP:{ServerIP},Port:{ServerPort},TagId:{tagId},Reason:{reason},ConsecutiveReadFail:{tagHealth.ConsecutiveReadFailures},NoGoodDurationMs:{(now - tagHealth.LastSuccessfulReadUtc).TotalMilliseconds:F0}{detailSuffix}");
                }
            }

            if (_stationHealthByStation.TryGetValue(station, out var stationHealth))
            {
                stationHealth.ConsecutiveReadFailures++;
                if ((now - stationHealth.LastSuccessfulReadUtc) >= TagNoGoodLogInterval)
                {
                    DataAcqLogger.Logger.Warn(
                        $"ModbusTcpDataServer StationNoGood IP:{ServerIP},Port:{ServerPort},Station:{station},Reason:{reason},ConsecutiveReadFail:{stationHealth.ConsecutiveReadFailures},NoGoodDurationMs:{(now - stationHealth.LastSuccessfulReadUtc).TotalMilliseconds:F0}{detailSuffix}");
                }
            }
        }

        private TagReadOutcome TryReadTag(Socket socket, TagDto tag, out bool communicationError, out string? failureDetail)
        {
            communicationError = false;
            failureDetail = null;
            var clientId = Convert.ToInt32(tag.TagTopic);
            var station = (byte)clientId;
            var array = tag.TagAddress.Split(';');

            if (array.Length == 2)
            {
                var start = Convert.ToUInt16(array[0].Substring(2));
                var count = Convert.ToUInt16(array[1].Substring(2));
                var readResult = ReadRegisterWithRetry(socket, station, start, count);
                if (readResult.IsCommunicationError)
                {
                    communicationError = true;
                    failureDetail = readResult.Message;
                    return TagReadOutcome.ReadFailed;
                }

                if (readResult.IsSucceed && readResult.Result.Length > 0 && count == 1)
                {
                    tag.RealtimeValue = readResult.Result[0].ToString();
                    tag.LastUpdateTime = DateTime.Now;
                    tag.Status = "Good";
                    return TagReadOutcome.Good;
                }

                failureDetail = readResult.Message;
                return TagReadOutcome.ReadFailed;
            }

            if (array.Length == 3)
            {
                var start = Convert.ToUInt16(array[0].Substring(2));
                var count = Convert.ToUInt16(array[1].Substring(2));
                var func = array[2].Substring(2);

                if (func == "1")
                {
                    var readResult = ReadCoils(socket, ModbusTcpEndpointRegistry.NextTransactionId(ServerIP, ServerPort), station, start, count);
                    if (readResult.IsCommunicationError)
                    {
                        communicationError = true;
                        failureDetail = readResult.Message;
                        return TagReadOutcome.ReadFailed;
                    }

                    if (readResult.IsSucceed && readResult.Result.Length == 1)
                    {
                        tag.RealtimeValue = readResult.Result[0] ? "1" : "0";
                        tag.LastUpdateTime = DateTime.Now;
                        tag.Status = "Good";
                        return TagReadOutcome.Good;
                    }

                    if (readResult.IsSucceed && readResult.Result.Length > 1)
                    {
                        tag.RealtimeValue = "";
                        tag.LastUpdateTime = DateTime.Now;
                        tag.Status = "BadError";
                    }

                    failureDetail = readResult.Message;
                    return TagReadOutcome.ReadFailed;
                }

                if (func == "2")
                {
                    var readResult = ReadInputState(socket, ModbusTcpEndpointRegistry.NextTransactionId(ServerIP, ServerPort), station, start, count);
                    if (readResult.IsCommunicationError)
                    {
                        communicationError = true;
                        failureDetail = readResult.Message;
                        return TagReadOutcome.ReadFailed;
                    }

                    if (readResult.IsSucceed && readResult.Result.Length >= 1)
                    {
                        tag.RealtimeValue = readResult.Result[0] ? "1" : "0";
                        tag.LastUpdateTime = DateTime.Now;
                        tag.Status = "Good";
                        return TagReadOutcome.Good;
                    }

                    if (readResult.IsSucceed)
                    {
                        tag.RealtimeValue = "";
                        tag.LastUpdateTime = DateTime.Now;
                        tag.Status = "BadError";
                    }

                    failureDetail = readResult.Message;
                    return TagReadOutcome.ReadFailed;
                }

                if (func == "3")
                {
                    var readResult = ReadRegisterWithRetry(socket, station, start, count);
                    if (readResult.IsCommunicationError)
                    {
                        communicationError = true;
                        failureDetail = readResult.Message;
                        return TagReadOutcome.ReadFailed;
                    }

                    if (readResult.IsSucceed && readResult.Result.Length > 0 && count == 1)
                    {
                        tag.RealtimeValue = readResult.Result[0].ToString();
                        tag.LastUpdateTime = DateTime.Now;
                        tag.Status = "Good";
                        return TagReadOutcome.Good;
                    }

                    failureDetail = readResult.Message;
                    return TagReadOutcome.ReadFailed;
                }
            }

            return TagReadOutcome.ReadFailed;
        }

        private ResultInfomation<short[]> ReadRegisterWithRetry(Socket socket, byte station, ushort start, ushort count)
        {
            ResultInfomation<short[]>? last = null;
            for (var attempt = 0; attempt < MaxReadAttemptsOnTimeout; attempt++)
            {
                var readResult = ReadRegister(
                    socket,
                    ModbusTcpEndpointRegistry.NextTransactionId(ServerIP, ServerPort),
                    station,
                    start,
                    count);
                if (readResult.IsSucceed)
                {
                    return readResult;
                }

                last = readResult;
                if (!readResult.IsCommunicationError || !IsReceiveTimeoutDetail(readResult.Message))
                {
                    return readResult;
                }

                if (attempt < MaxReadAttemptsOnTimeout - 1)
                {
                    Thread.Sleep(50);
                }
            }

            return last!;
        }

        private static void ReceiveExact(Socket socket, byte[] buffer, int offset, int count)
        {
            int received = 0;
            while (received < count)
            {
                int n = socket.Receive(buffer, offset + received, count - received, SocketFlags.None);
                if (n <= 0)
                {
                    throw new Exception("连接已关闭，未收到完整响应。");
                }
                received += n;
            }
        }

        private byte[] ReceivePdu(Socket client, byte[] sendBuffers, byte station, bool allowTxResync)
        {
            int skipped = 0;
            const int maxSkipFrames = 5;
            const int maxProtocolResyncBytes = 512;

            while (true)
            {
                // MBAP Header: Transaction(2) + Protocol(2) + Length(2) + UnitId(1)
                // 若 TCP 流未对齐到帧头，协议标识符会“看起来无效”；通过 1 字节滑动重同步。
                byte[] mbap = new byte[7];
                ReceiveExact(client, mbap, 0, mbap.Length);

                int resyncBytes = 0;
                byte[] slip = new byte[1];
                while ((mbap[2] != 0x00 || mbap[3] != 0x00) && resyncBytes < maxProtocolResyncBytes)
                {
                    ReceiveExact(client, slip, 0, 1);
                    Array.Copy(mbap, 1, mbap, 0, 6);
                    mbap[6] = slip[0];
                    resyncBytes++;
                }

                if (mbap[2] != 0x00 || mbap[3] != 0x00)
                {
                    throw new Exception($"协议标识符无效（已尝试重同步 {resyncBytes} 字节）。");
                }

                int mbapLength = mbap[4] * 256 + mbap[5];
                int pduLength = mbapLength - 1; // Length includes UnitId
                if (pduLength < 1 || mbapLength > 260)
                {
                    throw new Exception($"响应PDU长度异常: MBAP长度={mbapLength}, PDU长度={pduLength}");
                }

                byte[] pdu = new byte[pduLength];
                ReceiveExact(client, pdu, 0, pdu.Length);

                bool txMatched = mbap[0] == sendBuffers[0] && mbap[1] == sendBuffers[1];
                if (!txMatched)
                {
                    if (!allowTxResync || ++skipped > maxSkipFrames)
                    {
                        throw new Exception("事务标识符不匹配，响应与请求不对应。");
                    }
                    // 继续读取下一帧，尝试重同步
                    continue;
                }

                if (mbap[6] != station)
                {
                    throw new Exception("站号不匹配。");
                }

                return pdu;
            }
        }

        /// <summary>
        /// 读寄存器
        /// </summary>
        /// <param name="client">Socket客户端</param>
        /// <param name="headCode">事务标识符</param>
        /// <param name="station">站号</param>
        /// <param name="address">指令</param>
        /// <param name="length">长度</param>
        /// <returns></returns>
        private ResultInfomation<short[]> ReadRegister(Socket client, ushort headCode, byte station, ushort address, ushort length)
        {
            var result = new ResultInfomation<short[]>
            {
                Result = Array.Empty<short>()
            };
            int oldReceiveTimeout = client.ReceiveTimeout;
            try
            {
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : ModbusTcpEndpointRegistry.SocketTimeoutMs;

                byte[] sendBuffers = BindByteData(headCode, station, ModbusFunctionCode.ReadRegister, address, length);
                client.Send(sendBuffers);

                byte[] pdu = ReceivePdu(client, sendBuffers, station, allowTxResync: true);
                byte reqFunction = sendBuffers[7];

                if (pdu[0] == (byte)(reqFunction + 0x80))
                {
                    result.Message = "设备返回异常响应";
                    return result;
                }
                if (pdu[0] != reqFunction || pdu.Length < 2)
                {
                    result.Message = "功能码不匹配或响应长度异常";
                    return result;
                }

                int actualByteCount = pdu[1];
                int expectedByteCount = length * 2;
                if (actualByteCount != expectedByteCount || pdu.Length < 2 + actualByteCount)
                {
                    result.Message = $"数据字节数不匹配: 期望{expectedByteCount}, 实际{actualByteCount}";
                    return result;
                }

                short[] values = new short[length];
                for (int i = 0; i < length; i++)
                {
                    int high = pdu[2 + i * 2];
                    int low = pdu[3 + i * 2];
                    values[i] = (short)((high << 8) | low);
                }

                result.IsSucceed = true;
                result.Result = values;
                return result;
            }
            catch (SocketException ex)
            {
                result.IsCommunicationError = true;
                result.Message = $"网络错误: {ex.SocketErrorCode} - {ex.Message}";
                return result;
            }
            catch (Exception ex)
            {
                result.IsCommunicationError = IsConnectionRelatedError(ex);
                result.Message = ex.Message;
                return result;
            }
            finally
            {
                client.ReceiveTimeout = oldReceiveTimeout;
            }
        }

        private static bool IsConnectionRelatedError(Exception ex)
        {
            if (ex is SocketException or IOException)
            {
                return true;
            }

            return IsStreamDesyncMessage(ex.Message);
        }

        private static bool IsStreamDesyncMessage(string? message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return false;
            }

            return message.Contains("连接已关闭", StringComparison.Ordinal)
                || message.Contains("未收到完整响应", StringComparison.Ordinal)
                || message.Contains("事务标识符不匹配", StringComparison.Ordinal)
                || message.Contains("协议标识符无效", StringComparison.Ordinal)
                || message.Contains("站号不匹配", StringComparison.Ordinal)
                || message.Contains("响应PDU长度异常", StringComparison.Ordinal);
        }

        public ResultInfomation<bool[]> ReadCoils(Socket client, ushort headCode, byte station, ushort address, ushort length)
        {
            ResultInfomation<bool[]> result = new();
            ushort newLength = 0;
            ushort realLength = length;  // 存储实际长度
            int oldReceiveTimeout = client.ReceiveTimeout;
            try
            {
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : ModbusTcpEndpointRegistry.SocketTimeoutMs;

                List<byte> byteResult = new List<byte>(); // 存储实际读取到的所有有效的byte数据
                ushort currentHeadCode = headCode;
                //循环读取
                while (length > 0)
                {
                    if (length > 248)  // 长度限制，不能超过248
                    {
                        length = (ushort)(length - 248);
                        newLength = 248;
                    }
                    else
                    {
                        newLength = length;
                        length = 0;
                    }
                    byte[] sendBuffers = BindByteData(currentHeadCode, station, ModbusFunctionCode.ReadCoil, address, newLength); // 组装报文
                    client.Send(sendBuffers);
                    byte[] pdu = ReceivePdu(client, sendBuffers, station, allowTxResync: true);

                    byte reqFunction = sendBuffers[7];
                    if (pdu[0] == (byte)(reqFunction + 0x80))
                    {
                        throw new Exception($"设备返回异常响应，功能码:0x{reqFunction:X2}");
                    }
                    if (pdu[0] != reqFunction || pdu.Length < 2)
                    {
                        throw new Exception("功能码不匹配或响应长度异常。");
                    }

                    int expectedByteCount = (newLength + 7) / 8;
                    int actualByteCount = pdu[1];
                    if (actualByteCount != expectedByteCount || pdu.Length < 2 + actualByteCount)
                    {
                        throw new Exception($"数据字节数不匹配: 期望{expectedByteCount}, 实际{actualByteCount}");
                    }

                    byte[] dataBytes = new byte[actualByteCount];
                    Array.Copy(pdu, 2, dataBytes, 0, actualByteCount);
                    byteResult.AddRange(dataBytes); // 仅拼接实际有效数据

                    address += newLength; // 下一个起始地址
                    currentHeadCode++;
                }
                result.IsSucceed = true;
                result.Result = ByteToBoolean(byteResult.ToArray(), realLength);
            }
            catch (SocketException ex)
            {
                result.IsSucceed = false;
                result.IsCommunicationError = true;
                result.Result = Array.Empty<bool>();
                result.Message = $"网络错误: {ex.SocketErrorCode} - {ex.Message}";
            }
            catch (Exception ex)
            {
                result.IsSucceed = false;
                result.IsCommunicationError = IsConnectionRelatedError(ex);
                result.Result = Array.Empty<bool>();
                result.Message = ex.Message;
            }
            finally
            {
                client.ReceiveTimeout = oldReceiveTimeout;
            }
            return result;
        }

        public ResultInfomation<bool[]> ReadInputState(Socket client, ushort headCode, byte station, ushort address, ushort length)
        {
            ResultInfomation<bool[]> result = new();
            const ushort MaxInputsPerRead = 2000;
            int oldReceiveTimeout = client.ReceiveTimeout;

            try
            {
                // 防止阻塞在半包/断连场景
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : ModbusTcpEndpointRegistry.SocketTimeoutMs;

                if (length == 0)
                {
                    result.IsSucceed = true;
                    result.Result = Array.Empty<bool>();
                    return result;
                }

                List<byte> byteResult = new List<byte>();
                ushort remainingLength = length;
                ushort currentAddress = address;
                ushort currentHeadCode = headCode;  // 使用局部变量，避免修改参数

                while (remainingLength > 0)
                {
                    // 计算本次读取长度
                    ushort readLength = remainingLength;
                    if (remainingLength > MaxInputsPerRead)
                    {
                        readLength = MaxInputsPerRead;
                    }

                    // 计算需要的字节数
                    int expectedByteCount = (readLength + 7) / 8;  // 向上取整

                    // 组装请求报文
                    byte[] sendBuffers = BindByteData(currentHeadCode, station,
                        ModbusFunctionCode.ReadInputDiscrete, currentAddress, readLength);

                    // 发送请求
                    client.Send(sendBuffers);

                    // 读取并在事务号不匹配时丢弃旧包重同步
                    byte[] pdu = ReceivePdu(client, sendBuffers, station, allowTxResync: true);

                    // 功能码校验（含异常响应）
                    byte reqFunction = sendBuffers[7];
                    if (pdu[0] == (byte)(reqFunction + 0x80))
                    {
                        byte exCode = pdu.Length >= 2 ? pdu[1] : (byte)0;
                        throw new Exception($"设备返回异常响应，异常码: 0x{exCode:X2}");
                    }
                    if (pdu[0] != reqFunction)
                    {
                        throw new Exception($"功能码不匹配: 请求0x{reqFunction:X2}, 响应0x{pdu[0]:X2}");
                    }

                    // 提取数据字节数（PDU: func(1) + byteCount(1) + data(N)）
                    int actualByteCount = pdu[1];
                    if (actualByteCount != expectedByteCount)
                    {
                        throw new Exception($"数据字节数不匹配: 期望{expectedByteCount}, 实际{actualByteCount}");
                    }

                    if (pdu.Length < 2 + actualByteCount)
                    {
                        throw new Exception("响应数据不完整。");
                    }

                    // 提取数据部分
                    byte[] dataBytes = new byte[actualByteCount];
                    Array.Copy(pdu, 2, dataBytes, 0, actualByteCount);
                    byteResult.AddRange(dataBytes);

                    // 更新状态
                    remainingLength -= readLength;
                    currentAddress += readLength;
                    currentHeadCode++;  // 递增事务ID
                }

                // 转换为布尔数组
                result.Result = ByteToBoolean(byteResult.ToArray(), length);
                result.IsSucceed = true;
            }
            catch (SocketException sex)
            {
                result.IsSucceed = false;
                result.IsCommunicationError = true;
                result.Message = $"网络错误: {sex.SocketErrorCode} - {sex.Message}";
                result.Result = Array.Empty<bool>();
            }
            catch (Exception ex)
            {
                result.IsSucceed = false;
                result.IsCommunicationError = IsConnectionRelatedError(ex);
                result.Message = $"读取失败: {ex.Message}";
                result.Result = Array.Empty<bool>();
            }
            finally
            {
                client.ReceiveTimeout = oldReceiveTimeout;
            }

            return result;
        }

        private bool[] ByteToBoolean(byte[] data, int length)
        {
            // 参数验证
            if (data == null || data.Length == 0)
            {
                return Array.Empty<bool>();
            }

            if (length <= 0)
            {
                return Array.Empty<bool>();
            }

            // 计算实际可转换的长度
            int maxBits = data.Length * 8;
            int actualLength = Math.Min(length, maxBits);
            bool[] result = new bool[actualLength];

            for (int i = 0; i < actualLength; i++)
            {
                int byteIndex = i / 8;
                int bitOffset = i % 8;

                // 使用位运算创建掩码
                byte mask = (byte)(1 << bitOffset);

                // 检查特定位是否为1
                result[i] = (data[byteIndex] & mask) != 0;
            }

            return result;
        }

        private byte[] BindByteData(ushort headCode, byte station, byte functionCode, ushort address, ushort length)
        {
            byte[] modbusTcpMsg = new byte[12];

            // 事务标识符（2字节）- 转换为网络字节序（大端）
            byte[] headBytes = BitConverter.GetBytes(headCode);
            if (BitConverter.IsLittleEndian)
            {
                modbusTcpMsg[0] = headBytes[1];  // 高位字节
                modbusTcpMsg[1] = headBytes[0];  // 低位字节
            }
            else
            {
                modbusTcpMsg[0] = headBytes[0];
                modbusTcpMsg[1] = headBytes[1];
            }

            // 协议标识符（2字节）：Modbus协议固定为0x0000
            modbusTcpMsg[2] = 0x00;
            modbusTcpMsg[3] = 0x00;

            // 长度（2字节）：从单元标识符开始到PDU结束的字节数，固定为0x0006
            modbusTcpMsg[4] = 0x00;
            modbusTcpMsg[5] = 0x06;

            // 单元标识符（1字节）：从站地址，TCP中通常为1-255
            modbusTcpMsg[6] = station;

            // 以下为PDU
            // 功能码（1字节）
            modbusTcpMsg[7] = functionCode;

            // 起始地址（2字节）- 转换为网络字节序
            byte[] addressBytes = BitConverter.GetBytes(address);
            if (BitConverter.IsLittleEndian)
            {
                modbusTcpMsg[8] = addressBytes[1];  // 高位字节
                modbusTcpMsg[9] = addressBytes[0];  // 低位字节
            }
            else
            {
                modbusTcpMsg[8] = addressBytes[0];
                modbusTcpMsg[9] = addressBytes[1];
            }

            // 寄存器数量（2字节）- 转换为网络字节序
            byte[] lengthBytes = BitConverter.GetBytes(length);
            if (BitConverter.IsLittleEndian)
            {
                modbusTcpMsg[10] = lengthBytes[1];  // 高位字节
                modbusTcpMsg[11] = lengthBytes[0];  // 低位字节
            }
            else
            {
                modbusTcpMsg[10] = lengthBytes[0];
                modbusTcpMsg[11] = lengthBytes[1];
            }

            return modbusTcpMsg;
        }

        private ResultInfomation<string> CheckReceiveBuffer(byte[] send, byte[] receive)
        {
            ResultInfomation<string> result = new();
            if ((send[7] + 0x80) == receive[7])
            {
                var str = ModbusFunctionCode.GetDescriptionByErrorCode(receive[8]);
                result.IsSucceed = false;
                result.Message = str;
            }
            else
            {
                result.IsSucceed = true;
            }

            return result;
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

    public class ResultInfomation<T>
    {
        public bool IsSucceed { get; set; } = false;
        public bool IsCommunicationError { get; set; } = false;
        public short Code { get; set; } = 0;
        public string Message { get; set; } = "";
        public T Result { get; set; }
    }
}
