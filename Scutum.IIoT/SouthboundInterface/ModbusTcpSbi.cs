using System.Net;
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
        private System.Net.Sockets.Socket? _Socket = null;
        private readonly object _HeadCodeLock = new object();
        private readonly object _StateLock = new object();
        private ushort _HeadCode = 1;
        private int _ConsecutiveReadFailureCount = 0;
        private DateTime _LastSuccessfulReadTime = DateTime.UtcNow;
        private const int MaxConsecutiveReadFailuresBeforeReconnect = 8;
        private static readonly TimeSpan MaxNoDataDurationBeforeReconnect = TimeSpan.FromSeconds(30);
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
        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        private ushort NextHeadCode()
        {
            lock (_HeadCodeLock)
            {
                if (_HeadCode == 0)
                {
                    _HeadCode = 1;
                }
                return _HeadCode++;
            }
        }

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
                StartMonitor();
            }
            else
            {
                _Tags.Clear();
                _Tags.AddRange(tags);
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
                _ConsecutiveReadFailureCount = 0;
                _LastSuccessfulReadTime = DateTime.UtcNow;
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
                CloseAndResetSocket();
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

                    bool hasAnyTagReadSucceeded = false;
                    bool hasCommunicationError = false;
                    bool isConnected = false;
                    try
                    {
                        var ip = IPAddress.Parse(ServerIP);
                        isConnected = EnsureConnected(ip);
                    }
                    catch (Exception ex)
                    {
                        hasCommunicationError = true;
                        DataAcqLogger.Logger.Error(string.Format("ModbusTcpDataServer IP:{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                    }

                    try
                    {
                        if (isConnected && _Socket != null && _Socket.Connected)
                        {
                            foreach (var tag in tagValues)
                            {
                                if (_State != ServiceState.Running)
                                    break;

                                try
                                {
                                    var clientId = Convert.ToInt32(tag.TagTopic);
                                    var array = tag.TagAddress.Split(';');
                                    if (array.Length == 2)
                                    {
                                        var start = Convert.ToUInt16(array[0].Substring(2));
                                        var count = Convert.ToUInt16(array[1].Substring(2));
                                        var readResult = ReadRegister(_Socket, NextHeadCode(), (byte)clientId, start, count);
                                        if (readResult.Any())
                                        {
                                            List<int> list = new List<int>();
                                            for (int i = 0; i < readResult.Length; i++)
                                            {
                                                list.Add(readResult[i]);
                                            }
                                            if (count == 1)
                                            {
                                                tag.RealtimeValue = list.First().ToString();
                                                tag.LastUpdateTime = DateTime.Now;
                                                tag.Status = "Good";
                                                hasAnyTagReadSucceeded = true;
                                            }
                                        }
                                    }
                                    if (array.Length == 3)
                                    {
                                        var start = Convert.ToUInt16(array[0].Substring(2));
                                        var count = Convert.ToUInt16(array[1].Substring(2));
                                        if (array[2].Substring(2) == "1")
                                        {
                                            var readResult = ReadCoils(_Socket, NextHeadCode(), (byte)clientId, start, count);
                                            if (readResult.IsSucceed)
                                            {
                                                if (readResult.Result.Any())
                                                {
                                                    if (readResult.Result.Length == 1)
                                                    {
                                                        tag.RealtimeValue = readResult.Result[0].ToString().ToLower() == "true" ? "1" : "0";
                                                        tag.LastUpdateTime = DateTime.Now;
                                                        tag.Status = "Good";
                                                        hasAnyTagReadSucceeded = true;
                                                    }
                                                    else
                                                    {
                                                        tag.RealtimeValue = "";
                                                        tag.LastUpdateTime = DateTime.Now;
                                                        tag.Status = "BadError";
                                                    }
                                                }
                                            }
                                        }
                                        if (array[2].Substring(2) == "2")
                                        {
                                            var readResult = ReadInputState(_Socket, NextHeadCode(), (byte)clientId, start, count);
                                            if (readResult.IsSucceed)
                                            {
                                                if (readResult.Result.Length >= 1)
                                                {
                                                    tag.RealtimeValue = readResult.Result[0].ToString().ToLower() == "true" ? "1" : "0";
                                                    tag.LastUpdateTime = DateTime.Now;
                                                    tag.Status = "Good";
                                                    hasAnyTagReadSucceeded = true;
                                                }
                                                else
                                                {
                                                    tag.RealtimeValue = "";
                                                    tag.LastUpdateTime = DateTime.Now;
                                                    tag.Status = "BadError";
                                                }
                                            }
                                        }
                                        if (array[2].Substring(2) == "3")
                                        {
                                            var readResult = ReadRegister(_Socket, NextHeadCode(), (byte)clientId, start, count);
                                            if (readResult != null && readResult.Any())
                                            {
                                                List<int> list = new List<int>();
                                                for (int i = 0; i < readResult.Length; i++)
                                                {
                                                    list.Add(readResult[i]);
                                                }
                                                if (count == 1)
                                                {
                                                    tag.RealtimeValue = list.First().ToString();
                                                    tag.LastUpdateTime = DateTime.Now;
                                                    tag.Status = "Good";
                                                    hasAnyTagReadSucceeded = true;
                                                }
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    hasCommunicationError = true;
                                    DataAcqLogger.Logger.Error(string.Format("ModbusTcpDataServer IP:{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                                }
                            }
                        }

                        if (hasAnyTagReadSucceeded)
                        {
                            MarkReadSuccess();
                        }
                        else
                        {
                            MarkReadFailure(hasCommunicationError ? "CommunicationException" : "NoSuccessfulTagValue");
                        }

                        OnTagChanged?.Invoke(tagValues);
                    }
                    catch (Exception ex)
                    {
                        DataAcqLogger.Logger.Error(string.Format("ModbusTcpDataServer IP:{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                        MarkReadFailure("CycleInvokeException");
                        // 与正常周期一致：本设备本轮读流程异常时仍将本实例全部测点置为 Bad，避免仅剩异常前状态
                        OnTagChanged?.Invoke(tagValues);
                    }
                }
            }
            finally
            {
                CloseAndResetSocket();
                lock (_StateLock)
                {
                    if (_State != ServiceState.Stopped)
                    {
                        _State = ServiceState.Stopped;
                    }
                }
            }
        }

        private bool EnsureConnected(IPAddress ip)
        {
            try
            {
                if (_Socket != null && _Socket.Connected)
                {
                    return true;
                }

                CloseAndResetSocket();
                _Socket = new System.Net.Sockets.Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                {
                    SendTimeout = 3000,
                    ReceiveTimeout = 3000,
                    NoDelay = true
                };

                _Socket.Connect(new IPEndPoint(ip, ServerPort));
                return _Socket.Connected;
            }
            catch
            {
                CloseAndResetSocket();
                return false;
            }
        }

        private void MarkReadSuccess()
        {
            _ConsecutiveReadFailureCount = 0;
            _LastSuccessfulReadTime = DateTime.UtcNow;
        }

        private void MarkReadFailure(string reason)
        {
            _ConsecutiveReadFailureCount++;
            var now = DateTime.UtcNow;
            var needReconnectByCount = _ConsecutiveReadFailureCount >= MaxConsecutiveReadFailuresBeforeReconnect;
            var needReconnectByTimeout = (now - _LastSuccessfulReadTime) >= MaxNoDataDurationBeforeReconnect;
            if (needReconnectByCount || needReconnectByTimeout)
            {
                DataAcqLogger.Logger.Error($"ModbusTcpDataServer TriggerReconnect IP:{ServerIP},Port:{ServerPort},Reason:{reason},ConsecutiveFail:{_ConsecutiveReadFailureCount},NoGoodDurationMs:{(now - _LastSuccessfulReadTime).TotalMilliseconds:F0}");
                CloseAndResetSocket();
                _ConsecutiveReadFailureCount = 0;
            }
        }

        private void CloseAndResetSocket()
        {
            if (_Socket == null)
            {
                return;
            }

            try
            {
                if (_Socket.Connected)
                {
                    _Socket.Shutdown(SocketShutdown.Both);
                }
            }
            catch
            {
            }

            try
            {
                _Socket.Close();
            }
            catch
            {
            }

            try
            {
                _Socket.Dispose();
            }
            catch
            {
            }

            _Socket = null;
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
        private short[] ReadRegister(Socket client, ushort headCode, byte station, ushort address, ushort length)
        {
            int oldReceiveTimeout = client.ReceiveTimeout;
            try
            {
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : 3000;

                // 组装并发送报文
                byte[] sendBuffers = BindByteData(headCode, station, ModbusFunctionCode.ReadRegister, address, length);
                client.Send(sendBuffers);

                byte[] pdu = ReceivePdu(client, sendBuffers, station, allowTxResync: true);
                byte reqFunction = sendBuffers[7];

                if (pdu[0] == (byte)(reqFunction + 0x80))
                {
                    return Array.Empty<short>();
                }
                if (pdu[0] != reqFunction || pdu.Length < 2)
                {
                    return Array.Empty<short>();
                }

                int actualByteCount = pdu[1];
                int expectedByteCount = length * 2;
                if (actualByteCount != expectedByteCount || pdu.Length < 2 + actualByteCount)
                {
                    return Array.Empty<short>();
                }

                short[] values = new short[length];
                for (int i = 0; i < length; i++)
                {
                    int high = pdu[2 + i * 2];
                    int low = pdu[3 + i * 2];
                    values[i] = (short)((high << 8) | low);
                }
                return values;
            }
            catch
            {
                return Array.Empty<short>();
            }
            finally
            {
                client.ReceiveTimeout = oldReceiveTimeout;
            }
        }

        public ResultInfomation<bool[]> ReadCoils(Socket client, ushort headCode, byte station, ushort address, ushort length)
        {
            ResultInfomation<bool[]> result = new();
            ushort newLength = 0;
            ushort realLength = length;  // 存储实际长度
            int oldReceiveTimeout = client.ReceiveTimeout;
            try
            {
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : 3000;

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
            catch (Exception ex)
            {
                result.IsSucceed = false;
                result.Result = new bool[0];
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
                client.ReceiveTimeout = oldReceiveTimeout > 0 ? oldReceiveTimeout : 3000;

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
                result.Message = $"网络错误: {sex.SocketErrorCode} - {sex.Message}";
                result.Result = Array.Empty<bool>();
            }
            catch (Exception ex)
            {
                result.IsSucceed = false;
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
        public short Code { get; set; } = 0;
        public string Message { get; set; } = "";
        public T Result { get; set; }
    }
}
