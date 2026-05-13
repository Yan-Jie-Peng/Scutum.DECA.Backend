using S7.Net;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IIoT.SouthboundInterface
{
    /// <summary>
    /// S7.Net is a plc driver that works only with Siemens PLC and only with Ethernet connection. 
    /// S7.Net is compatible with S7-200, S7-300, S7-400, S7-1200, S7-1500.
    /// </summary>
    public class S7ProfinetSbi : ISouthboundInterface
    {
        private int _Interval = 1000;
        private bool _IsRunning = false;
        private Task? _Task;
        private S7.Net.Plc? _Plc;
        private CpuType _CpuType;
        private string _IpAddress;
        private short _Rack;
        private short _Slot;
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
        public ServiceState CurrentState { get => _State; set => _State = value; }
        public event IIoT.Events.TagValueChangedEventHandler? OnTagChanged;

        /// <summary>
        /// ����S7 PLC��ȡ�ӿ�
        /// </summary>
        /// <param name="cpuType">cpu����</param>
        /// <param name="ip">ip��ַ</param>
        /// <param name="rack">�ܺ�</param>
        /// <param name="slot">�ۺ�</param>
        public S7ProfinetSbi(CpuType cpuType, string ip, short rack, short slot,int interval)
        {
            _CpuType = cpuType;
            _IpAddress = ip;
            _Rack = rack;
            _Slot = slot;
            _Interval = interval;
            _Task = new Task(DoWork);
        }

        private void DoWork()
        {
            while (_IsRunning)
            {
                //ͬ���ӳ�
                Thread.Sleep(_Interval);

                //����PlcͨѶ
                if (_Plc == null)
                    _Plc = new Plc(_CpuType, _IpAddress, _Rack, _Slot);
                try
                {
                    if (_Plc.IsConnected == false)
                        _Plc.Open();                   
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error(string.Format("��PlcDataServer��Plc�����쳣��IP��{0},Ex:", _IpAddress) + ex.Message);
                }

                //��ȡ���ݵ�λ
                //Read S7 Word:
                //ushort result = (ushort)plc.Read("DB1.DBW0"); 
                //Write S7 Word:
                //ushort val = 40000;
                //plc.Write("DB1.DBW0", val); 

                //Read S7 Int / Dec, you need to use the method ConvertToShort(): 
                //short result = ((ushort)plc.Read("DB1.DBW0")).ConvertToShort(); 
                //Write S7 Int / Dec, you need to use the method ConvertToUshort(): 
                //short value = -100;
                //plc.Write("DB1.DBW0", value.ConvertToUshort()); 

                //Read S7 DWord:
                //uint result = (uint)plc.Read("DB1.DBD40"); 
                //Write S7 DWord:
                //uint val = 1000;
                //plc.Write("DB1.DBD40", val); 

                //Read S7 Dint, you need to use ConvertToInt(): 
                //int result2 = ((uint)plc.Read("DB1.DBD60")).ConvertToInt(); 
                //Write S7 Dint:
                //int value = -60000;
                //plc.Write("DB1.DBD60", value); 
                //Read S7 Real, you need to use ConvertToDouble(): 
                //double result = ((uint)plc.Read("DB1.DBD40")).ConvertToDouble(); 
                //Write S7 Real, you need to use ConvertToInt(): 
                //double val = 35.687;
                //plc.Write("DB1.DBD40", val.ConvertToUInt()); 
                //Read bool from byte
                //byte myByte = 5; // 0000 0101 
                //myByte.SelectBit(0) // true 
                //myByte.SelectBit(1) // false
                try
                {
                    List<Data.Dtos.TagDto> mIoTags = _Tags.Where(c => c.TagType == (int)(TagType.IO)).ToList();
                    List<Data.Dtos.TagDto> tagValues = new List<Data.Dtos.TagDto>();
                    if (_Plc != null && _Plc.IsConnected)
                    {
                        foreach (var tag in _Tags)
                        {
                            //����"DB1.DBW0"
                            object? oResult = _Plc.Read(tag.TagAddress);
                            string sResult = string.Empty;
                            switch (tag.ValueType)
                            {                                
                                case (int)(Core.ValueType.Int16):
                                case (int)(Core.ValueType.Int):
                                case (int)(Core.ValueType.UInt):
                                    break;
                                case (int)(Core.ValueType.Float):
                                case (int)(Core.ValueType.Boolean):
                                case (int)(Core.ValueType.String):
                                default:
                                    break;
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
                                RealtimeValue = sResult,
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
                    DataAcqLogger.Logger.Error(string.Format("��PlcDataServer�����ݲɼ��쳣��IP��{0},Ex:", _IpAddress) + ex.Message);
                }
            }
        }

        public Task StartMonitor()
        {
            _IsRunning = true;
            _Task?.Start();
            return Task.CompletedTask;
        }

        public Task StopMonitor()
        {
            _IsRunning = false;
            if (_Plc != null)
            {
                if (_Plc.IsConnected)
                {
                    _Plc.Close();
                }
            }
            return Task.CompletedTask;
        }

        public TagDto Read(TagDto tag)
        {
            throw new NotImplementedException();
        }

        public List<TagDto> ReadList(List<TagDto> tags)
        {
            throw new NotImplementedException();
        }

        public bool Write(TagDto tag)
        {
            throw new NotImplementedException();
        }

        public bool WriteList(List<TagDto> tags)
        {
            throw new NotImplementedException();
        }
    }
}
