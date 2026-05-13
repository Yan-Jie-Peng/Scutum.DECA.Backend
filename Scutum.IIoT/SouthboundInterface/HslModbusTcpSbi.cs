using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Scutum.Core;
using Scutum.Data.Dtos;
using HslCommunication.ModBus;

namespace Scutum.IIoT.SouthboundInterface
{
    public class HslModbusTcpSbi : ISouthboundInterface
    {
        public int Interval { get => _Interval; set => _Interval = value; }
        private int _Interval = 1000;
        public string ServerIP { get; set; } = string.Empty;
        public int ServerPort { get; set; } = 502;
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        private ServiceState _State = ServiceState.Waiting;
        public ServiceState CurrentState { get => _State; set => _State = value; }

        private ModbusTcpNet? _ModbusTcpNet = null;

        private Task? _Task = null;
        private System.Net.Sockets.Socket? _Socket = null;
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

        public HslModbusTcpSbi(string ip, int port, string userId, string password, int interval)
        {
            ServerIP = ip;
            ServerPort = port;
            UserId = userId;
            Password = password;
            Interval = interval;
            //���������߳�
            _Task = new Task(DoWork);
        }

        ~HslModbusTcpSbi()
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
            _State = ServiceState.Running;
            _Task.Start();
            return Task.CompletedTask;
        }

        public Task StopMonitor()
        {
            _State = ServiceState.Stopped;
            if (_Socket != null)
            {
                if (_Socket.Connected)
                {
                    _Socket.Shutdown(SocketShutdown.Both);
                    _Socket.Close();
                }
                else
                {
                    _Socket.Close();
                }
            }
            return Task.CompletedTask;
        }

        private void DoWork()
        {
            _ModbusTcpNet = new ModbusTcpNet();

            if (!string.IsNullOrEmpty(ServerIP))
            {
                string ServerHost = "http://" + ServerIP + ":" + ServerPort;
                if (!DataPool.Instance.DaqMonitor.Sbis.Any(m => m.ClientType == "ModbusTcp" && m.ClientHost == ServerHost))
                {
                    ClientMonitorDto clientMonitor = new ClientMonitorDto()
                    {
                        ClientType = "ModbusTcp",
                        ClientHost = ServerHost,
                        TagCount = _Tags.Where(m => m.TagType == (int)TagType.IO).Count(),
                        RunningStatus = false,
                        ConnectStatus = false
                    };
                    DataPool.Instance.DaqMonitor.Sbis.Add(clientMonitor);
                }

                DataPool.Instance.DaqMonitor.Sbis.First(m => m.ClientType == "ModbusTcp" && m.ClientHost == ServerHost).RunningStatus = true;
                if (_Socket != null)
                {
                    DataPool.Instance.DaqMonitor.Sbis.First(m => m.ClientType == "ModbusTcp" && m.ClientHost == ServerHost).ConnectStatus = _Socket.Connected;
                }
                else
                {
                    DataPool.Instance.DaqMonitor.Sbis.First(m => m.ClientType == "ModbusTcp" && m.ClientHost == ServerHost).ConnectStatus = false;
                }

            }
            while (_State == ServiceState.Running)
            {
                //ͬ���ӳ�
                Thread.Sleep(_Interval);

                //��ȡ���ݵ�λ
                var tagValues = new List<Data.Dtos.TagDto>();

                //�ȸ����е�ֵ��ΪBad
                foreach (var tag in _Tags)
                {
                    tagValues.Add(new Data.Dtos.TagDto
                    {
                        TagId = tag.TagId,
                        DeviceId = tag.DeviceId,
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

                //����socketͨѶ
                var ip = IPAddress.Parse(ServerIP);
                if (_Socket == null)
                    _Socket = new System.Net.Sockets.Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                try
                {
                    if (!_Socket.Connected)
                    {
                        if (_Socket.LocalEndPoint != null)
                        {
                            _Socket.Shutdown(SocketShutdown.Both);
                            _Socket.Disconnect(true);
                            _Socket.Dispose();
                            _Socket = null;
                        }

                        if (_Socket != null)
                            _Socket.Connect(new IPEndPoint(ip, ServerPort));
                    }
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error(string.Format("��ModbusTcpDataServer��Socket�����쳣��IP��{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                }

                try
                {
                    if (_Socket != null && _Socket.Connected)
                    {
                        foreach (var tag in tagValues)
                        {
                            var array = tag.TagAddress.Split(';');
                            if (array.Length == 2)
                            {
                                var start = Convert.ToUInt16(array[0].Substring(2));
                                var count = Convert.ToUInt16(array[1].Substring(2));
                                var readResult = ReadRegister(_Socket, 3, start, count);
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
                                    }
                                }
                            }
                        }
                    }

                    //֪ͨ���ݸ���
                    OnTagChanged?.Invoke(tagValues);
                }
                catch (Exception ex)
                {
                    if (_Socket != null && _Socket.LocalEndPoint != null)
                    {
                        _Socket.Shutdown(SocketShutdown.Both);
                        _Socket.Disconnect(true);
                        _Socket.Dispose();
                        _Socket = null;
                    }

                    DataAcqLogger.Logger.Error(string.Format("��ModbusTcpDataServer�����ݲɼ��쳣��IP��{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                }
            }
        }

        private short[] ReadRegister(System.Net.Sockets.Socket socket, byte function, ushort address, ushort length)
        {
            address = Convert.ToUInt16(address - 1);
            byte[] buffer;
            buffer = SendCommand(function, address, length);
            socket.SendTimeout = 500;
            socket.Send(buffer);
            byte[] receviceBuffer = new byte[1024];
            socket.Receive(receviceBuffer);
            if (receviceBuffer[7] != buffer[7])
            {
                return new short[0];
            }
            int receviceDataLength = receviceBuffer[4] * 256 + receviceBuffer[5] - 3;
            byte[] receviceDataBuffer = new byte[receviceDataLength];
            Array.Copy(receviceBuffer, 9, receviceDataBuffer, 0, receviceDataLength);
            List<short> list = new List<short>();
            for (int i = 0; i < receviceDataLength; i += 2)
            {
                list.Add(IPAddress.HostToNetworkOrder(BitConverter.ToInt16(receviceDataBuffer, i)));
            }
            return list.ToArray();
        }

        private byte[] SendCommand(byte function, ushort address, ushort length)
        {
            byte[] buffer = new byte[12];
            buffer[0] = 0x00;
            buffer[1] = 0x01;
            buffer[2] = 0x00;
            buffer[3] = 0x00;
            buffer[4] = 0x00;
            buffer[5] = 0x06;
            buffer[6] = 0x01;
            buffer[7] = function;
            buffer[8] = BitConverter.GetBytes(address)[1];
            buffer[9] = BitConverter.GetBytes(address)[0];
            buffer[10] = BitConverter.GetBytes(length)[1];
            buffer[11] = BitConverter.GetBytes(length)[0];

            return buffer;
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
