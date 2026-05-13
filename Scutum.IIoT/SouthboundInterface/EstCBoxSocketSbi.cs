using System.Net;
using System.Net.Sockets;
using Scutum.Core;

namespace Scutum.IIoT.SouthboundInterface
{
    public class EstCBoxSocketSbi : ISouthboundInterface
    {
        private int _Interval = 1000;
        private ServiceState _State = ServiceState.Waiting;
        private Task? _Task = null;
        private System.Net.Sockets.Socket? _Socket = null;
        private List<Data.Dtos.TagDto> _Tags = new List<Data.Dtos.TagDto>();
        public List<Data.Dtos.TagDto> MonitoredTags { get { return _Tags; } set { _Tags = value; } }
        public int Interval { get => _Interval; set => _Interval = value; }
        public ServiceState CurrentState { get => _State; set => _State = value; }

        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;
        public string ServerIP { get; set; } = string.Empty;
        public int ServerPort { get; set; } = 502;

        public EstCBoxSocketSbi(string ip, int port, int interval)
        {
            ServerIP = ip;
            ServerPort = port;
            _Interval = interval;
            _Task = new Task(DoWork);
        }

        private void DoWork()
        {
            while (_State == ServiceState.Running)
            {
                //ͬ���ӳ�
                Thread.Sleep(Interval);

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
                    DataAcqLogger.Logger.Error(string.Format("��SocketDataServer��Socket�����쳣��IP��{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                }

                //��ȡ���ݵ�λ
                try
                {
                    var tagValues = new List<Data.Dtos.TagDto>();
                    if (_Socket != null && _Socket.Connected)
                    {
                        foreach (var tag in _Tags)
                        {
                            //Socket TagAddress��GetCmd:cmd1,SetCmd:cmd2
                            //���Ͷ�ȡָ��
                            string[] mCmds = tag.TagAddress.Split(',');
                            string? getCmd = Array.Find(mCmds, m => m.StartsWith("GetCmd"));
                            string? setCmd = Array.Find(mCmds, m => m.StartsWith("SetCmd"));
                            if (!string.IsNullOrEmpty(getCmd))
                            {
                                var i = getCmd.IndexOf(':');
                                if (i != -1 && i < getCmd.Length - 1)
                                {
                                    string sCmd = getCmd.Substring(i + 1);
                                    if (!string.IsNullOrEmpty(sCmd))
                                    {
                                        byte[] baCmd = HexStringToByteArray(sCmd);
                                        _Socket.Send(baCmd);
                                    }
                                }
                            }

                            //��������
                            byte[] arrMsgRec = new byte[1024];
                            int length = -1;
                            length = _Socket.Receive(arrMsgRec);
                            string tagValue = ByteToHexString(arrMsgRec, length);

                            //���ͻظ�ָ��
                            if (!string.IsNullOrEmpty(setCmd))
                            {
                                var i = setCmd.IndexOf(':');
                                if (i != -1 && i < setCmd.Length - 1)
                                {
                                    string sCmd = setCmd.Substring(i + 1);
                                    if (!string.IsNullOrEmpty(sCmd))
                                    {
                                        byte[] baCmd = HexStringToByteArray(sCmd);
                                        _Socket.Send(baCmd);
                                    }
                                }
                            }
                            //����tagValue
                            tagValues.Add(new Data.Dtos.TagDto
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
                                RealtimeValue = tag.RealtimeValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                    }
                    else
                    {
                        foreach (var tag in _Tags)
                        {
                            tagValues.Add(new Data.Dtos.TagDto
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
                                RealtimeValue = tag.RealtimeValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                    }

                    //֪ͨ���ݸ���
                    OnTagChanged?.Invoke(tagValues);
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error(string.Format("��SocketDataServer�����ݲɼ��쳣��IP��{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
                }
            }
        }

        public void SendFeedback()
        {
            try
            {
                byte[] cmd = HexStringToByteArray("0100FFFF");
                _Socket?.Send(cmd);
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error(string.Format("��SocketDataServer�����ͷ���ʧ�ܣ�IP��{0},Port:{1},Ex:", ServerIP, ServerPort) + ex.Message);
            }
        }

        public void SetTags(List<Data.Dtos.TagDto> tags)
        {
            if (_State == ServiceState.Running)
            {
                Shutdown();
                _Tags.Clear();
                _Tags.AddRange(tags);
                Startup();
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

        public void Shutdown()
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
        }

        public void Startup()
        {
            _State = ServiceState.Running;
            _Task?.Start();
        }

        /// <summary>
        /// �ַ���ת16����
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private byte[] HexStringToByteArray(string s)
        {
            s = s.Replace(" ", "");
            byte[] buffer = new byte[s.Length / 2];
            for (int i = 0; i < s.Length; i += 2)
                buffer[i / 2] = (byte)Convert.ToByte(s.Substring(i, 2), 16);
            return buffer;
        }
        /// <summary>
        /// �ֽ�����ת16�����ַ���
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        private string ByteToHexString(byte[] bytes, int length)
        {
            string returnStr = "";
            if (bytes != null)
            {
                for (int i = 0; i < length; i++)
                {
                    returnStr += bytes[i].ToString("X2");
                }
            }
            return returnStr;
        }

        Task ISouthboundInterface.StartMonitor()
        {
            throw new NotImplementedException();
        }

        Task ISouthboundInterface.StopMonitor()
        {
            throw new NotImplementedException();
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
