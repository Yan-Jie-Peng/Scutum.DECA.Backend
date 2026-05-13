using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public class IotService : IIotService
    {
        private readonly ScutumContext _DBContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public IotService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DBContext = context;
            _Appsetting = settings;
        }

        #region Channel

        public List<Core.EnumEntry<Core.ChannelType, int>> GetChannelTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ChannelType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.ScanType, int>> GetScanTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ScanType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.Parity, int>> GetParityList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.Parity, int>();
            }
            catch
            {
                throw;
            }
        }

        public void CreateChannel(ChannelDto entity)
        {
            try
            {
                if (entity == null)
                    throw new BusinessException("实体不能为null");

                if (entity.ChannelType == 0)
                    throw new BusinessException("通道类型不能为空");

                if (string.IsNullOrEmpty(entity.ChannelName))
                    throw new BusinessException("通道名称不能为空");

                //保存Channel
                var model = new Channel()
                {
                    ChannelId = 0,
                    ChannelType = entity.ChannelType,
                    ChannelName = entity.ChannelName,
                    ScanInterval = entity.ScanInterval,
                    ScanType = entity.ScanType,
                    TimeoutInterval = entity.TimeoutInterval,
                    RetryTimes = entity.RetryTimes,
                    AutoRecoveryInterval = entity.AutoRecoveryInterval,
                    Memo = entity.Memo,
                };

                //保存对应的Channel
                if (entity.ChannelType == (int)Core.ChannelType.Serial)
                {
                    var serialChannel = new SerialChannel()
                    {
                        SerialChannelId = 0,
                        ChannelId = model.ChannelId,
                        PortName = entity.SerialChannel.PortName,
                        BaudRate = entity.SerialChannel.BaudRate,
                        Parity = entity.SerialChannel.Parity,
                        DataBits = entity.SerialChannel.DataBits,
                        StopBits = entity.SerialChannel.StopBits,
                        Handshake = entity.SerialChannel.Handshake,
                    };
                    model.SerialChannel.Add(serialChannel);
                }
                else
                {
                    var tcpipChannel = new TcpipChannel()
                    {
                        TcpipChannelId = 0,
                        ChannelId = model.ChannelId,
                        IPAddress = entity.TcpipChannel.IPAddress,
                        Port = entity.TcpipChannel.Port,
                    };
                    model.TcpipChannel.Add(tcpipChannel);
                }

                _DBContext.Channel.Add(model);
                _DBContext.SaveChanges();
            }
            catch
            {
                throw;
            }
        }

        public void UpdateChannel(ChannelDto entity)
        {
            try
            {
                var model = _DBContext.Channel
                    .Include(a => a.SerialChannel)
                    .Include(a => a.TcpipChannel)
                    .FirstOrDefault(a => a.ChannelId == entity.ChannelId);
                if (model == null)
                    throw new BusinessException("通道不存在");

                // 修改通道仅支持修改通道名称和备注
                model.ChannelName = entity.ChannelName;
                model.Memo = entity.Memo;
                _DBContext.SaveChanges();

                // 根据通道类型判断修改那个
                if (entity.ChannelType == (int)Core.ChannelType.Serial)
                {
                    var serialChannel = model.SerialChannel.FirstOrDefault();

                    serialChannel.PortName = entity.SerialChannel.PortName;
                    serialChannel.BaudRate = entity.SerialChannel.BaudRate;
                    serialChannel.Parity = entity.SerialChannel.Parity;
                    serialChannel.DataBits = entity.SerialChannel.DataBits;
                    serialChannel.StopBits = entity.SerialChannel.StopBits;
                    serialChannel.Handshake = entity.SerialChannel.Handshake;

                    _DBContext.SaveChanges();
                }
                else
                {
                    var tcpipChannel = model.TcpipChannel.FirstOrDefault();

                    tcpipChannel.IPAddress = entity.TcpipChannel.IPAddress;
                    tcpipChannel.Port = entity.TcpipChannel.Port;

                    _DBContext.SaveChanges();
                }

            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteChannelByID(int id)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var model = _DBContext.Channel.Find(id);
                    if (model == null)
                        throw new BusinessException("通道不存在");

                    // 通道下有设备不可删除
                    if (_DBContext.Device.Where(a => a.ChannelId == model.ChannelId).Count() > 0)
                        throw new BusinessException("通道下具有设备不可删除");

                    // 删除通道对应的扩展表
                    if (model.ChannelType == (int)Core.ChannelType.Serial)
                    {
                        _DBContext.SerialChannel.RemoveRange(_DBContext.SerialChannel.Where(a => a.ChannelId == model.ChannelId));
                        _DBContext.SaveChanges();
                    }
                    else
                    {
                        _DBContext.TcpipChannel.RemoveRange(_DBContext.TcpipChannel.Where(a => a.ChannelId == model.ChannelId));
                        _DBContext.SaveChanges();
                    }

                    // 删除通道
                    _DBContext.Channel.Remove(model);
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ChannelDto GetChannelByID(int id)
        {
            try
            {
                var query = from a in _DBContext.Channel.AsNoTracking()
                            where a.ChannelId == id
                            select new ChannelDto
                            {
                                ChannelId = a.ChannelId,
                                ChannelType = a.ChannelType,
                                ChannelName = a.ChannelName,
                                ScanInterval = a.ScanInterval,
                                ScanType = a.ScanType,
                                TimeoutInterval = a.TimeoutInterval,
                                RetryTimes = a.RetryTimes,
                                AutoRecoveryInterval = a.AutoRecoveryInterval,
                                Memo = a.Memo,
                                SerialChannel = (from aa in _DBContext.SerialChannel.AsNoTracking()
                                                 where aa.ChannelId == a.ChannelId
                                                 select new SerialChannelDto
                                                 {
                                                     SerialChannelId = aa.SerialChannelId,
                                                     ChannelId = aa.ChannelId,
                                                     PortName = aa.PortName,
                                                     BaudRate = aa.BaudRate,
                                                     Parity = aa.Parity,
                                                     DataBits = aa.DataBits,
                                                     StopBits = aa.StopBits,
                                                     Handshake = aa.Handshake,
                                                 }).FirstOrDefault(),
                                TcpipChannel = (from ba in _DBContext.TcpipChannel.AsNoTracking()
                                                where ba.ChannelId == a.ChannelId
                                                select new TcpipChannelDto
                                                {
                                                    TcpipChannelId = ba.TcpipChannelId,
                                                    ChannelId = ba.ChannelId,
                                                    IPAddress = ba.IPAddress,
                                                    Port = ba.Port,
                                                }).FirstOrDefault(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("鏈壘鍒板綋鍓嶉€氶亾淇℃伅");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ChannelDto> GetChannelList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DBContext.Channel.AsNoTracking()
                            select new ChannelDto
                            {
                                ChannelId = a.ChannelId,
                                ChannelType = a.ChannelType,
                                ChannelName = a.ChannelName,
                                ScanInterval = a.ScanInterval,
                                ScanType = a.ScanType,
                                TimeoutInterval = a.TimeoutInterval,
                                RetryTimes = a.RetryTimes,
                                AutoRecoveryInterval = a.AutoRecoveryInterval,
                                Memo = a.Memo,
                                SerialChannel = (from aa in _DBContext.SerialChannel.AsNoTracking()
                                                 where aa.ChannelId == a.ChannelId
                                                 select new SerialChannelDto
                                                 {
                                                     SerialChannelId = aa.SerialChannelId,
                                                     ChannelId = aa.ChannelId,
                                                     PortName = aa.PortName,
                                                     BaudRate = aa.BaudRate,
                                                     Parity = aa.Parity,
                                                     DataBits = aa.DataBits,
                                                     StopBits = aa.StopBits,
                                                     Handshake = aa.Handshake,
                                                 }).FirstOrDefault(),
                                TcpipChannel = (from ba in _DBContext.TcpipChannel.AsNoTracking()
                                                where ba.ChannelId == a.ChannelId
                                                select new TcpipChannelDto
                                                {
                                                    TcpipChannelId = ba.TcpipChannelId,
                                                    ChannelId = ba.ChannelId,
                                                    IPAddress = ba.IPAddress,
                                                    Port = ba.Port,
                                                }).FirstOrDefault(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Device

        public List<Core.EnumEntry<Core.CommPortocol, int>> GetCommPortocolList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.CommPortocol, int>();
            }
            catch
            {
                throw;
            }
        }

        public QueryResult<DeviceTypeDto> GetDeviceTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DBContext.DeviceType
                            select new DeviceTypeDto
                            {
                                DeviceTypeId = a.DeviceTypeId,
                                ChannelType = a.ChannelType,
                                DeviceTypeCode = a.DeviceTypeCode,
                                DeviceTypeName = a.DeviceTypeName,
                                CommPortocol = a.CommPortocol,
                                Manufacturer = a.Manufacturer,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.SecurityMode, int>> GetSecurityModeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.SecurityMode, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.AuthMode, int>> GetAuthModeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.AuthMode, int>();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 创建Device
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void CreateDevice(DeviceDto entity)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    if (!_DBContext.Channel.Any(a => a.ChannelId == entity.ChannelId))
                        throw new BusinessException("当前通道不存在，请检查。");

                    var model = new Device()
                    {
                        DeviceId = 0,
                        ChannelId = entity.ChannelId,
                        DeviceTypeId = entity.DeviceTypeId,
                        DeviceName = entity.DeviceName,
                        DeviceModel = entity.DeviceModel,
                        DeviceSn = entity.DeviceSn,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo
                    };
                    _DBContext.Device.Add(model);
                    _DBContext.SaveChanges();

                    // 根据通信协议来判断添加那个Device
                    if (entity.CommPortocol == 1010)
                    {
                        if (string.IsNullOrEmpty(entity.OpcUaDevice.EndpointUrl))
                            throw new BusinessException("Url地址不可为空，请检查。");

                        var opcUa = new OpcUaDevice()
                        {
                            OpcUaDeviceId = 0,
                            DeviceId = model.DeviceId,
                            EnableEndpointUrl = entity.OpcUaDevice.EnableEndpointUrl,
                            EndpointUrl = entity.OpcUaDevice.EndpointUrl,
                            UserName = entity.OpcUaDevice.UserName,
                            Password = entity.OpcUaDevice.Password,
                            SecurityMode = entity.OpcUaDevice.SecurityMode,
                            AuthMode = entity.OpcUaDevice.AuthMode,
                            CertificateFile = entity.OpcUaDevice.CertificateFile,
                            PrivateKeyFile = entity.OpcUaDevice.PrivateKeyFile,
                            MaxNodesPerRead = entity.OpcUaDevice.MaxNodesPerRead,
                            EnableSubscription = entity.OpcUaDevice.EnableSubscription,
                            PublishingInterval = entity.OpcUaDevice.PublishingInterval,
                        };
                        _DBContext.OpcUaDevice.Add(opcUa);
                        _DBContext.SaveChanges();

                        var opcUaTagTemplates = _DBContext.DeviceTagTmpl.Where(m => m.DeviceTypeId == entity.DeviceTypeId).ToList();
                        List<Tag> opcUaTagList = new List<Tag>();
                        foreach (var tag in opcUaTagTemplates)
                        {
                            opcUaTagList.Add(new Tag()
                            {
                                TagId = 0,
                                DeviceId = model.DeviceId,
                                TagType = tag.TagType,
                                TagName = tag.TagName,
                                TagTopic = tag.TagTopic,
                                TagAddress = tag.TagAddress,
                                CalcMethod = tag.CalcMethod,
                                CalcExpression = tag.CalcExpression,
                                RwType = tag.RwType,
                                ValueType = tag.ValueType,
                                DefaultValue = tag.DefaultValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                        _DBContext.Tag.AddRange(opcUaTagList);
                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1020)
                    {
                        var mqtt = new MqttDevice()
                        {
                            MqttDeviceId = 0,
                            DeviceId = model.DeviceId,
                            UserName = entity.MqttDevice.UserName,
                            Password = entity.MqttDevice.Password,
                        };
                        _DBContext.MqttDevice.Add(mqtt);
                        _DBContext.SaveChanges();

                        var mqttTagTemplates = _DBContext.DeviceTagTmpl.Where(m => m.DeviceTypeId == entity.DeviceTypeId).ToList();
                        List<Tag> mqttTagList = new List<Tag>();
                        foreach (var tag in mqttTagTemplates)
                        {
                            mqttTagList.Add(new Tag()
                            {
                                TagId = 0,
                                DeviceId = model.DeviceId,
                                TagType = tag.TagType,
                                TagName = tag.TagName,
                                TagTopic = tag.TagTopic,
                                TagAddress = tag.TagAddress,
                                CalcMethod = tag.CalcMethod,
                                CalcExpression = tag.CalcExpression,
                                RwType = tag.RwType,
                                ValueType = tag.ValueType,
                                DefaultValue = tag.DefaultValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                        _DBContext.Tag.AddRange(mqttTagList);
                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1030)
                    {
                        if (entity.ModbusTcpDevice.Station == 0)
                            throw new BusinessException("�˿ںŲ���Ϊ��");

                        var modbusTcp = new ModbusTcpDevice()
                        {
                            ModbusTcpDeviceId = 0,
                            DeviceId = model.DeviceId,
                            Station = entity.ModbusTcpDevice.Station,
                        };
                        _DBContext.ModbusTcpDevice.Add(modbusTcp);
                        _DBContext.SaveChanges();

                        var modbusTcpTagTemplates = _DBContext.DeviceTagTmpl.Where(m => m.DeviceTypeId == entity.DeviceTypeId).ToList();
                        List<Tag> modbusTcpTagList = new List<Tag>();
                        foreach (var tag in modbusTcpTagTemplates)
                        {
                            modbusTcpTagList.Add(new Tag()
                            {
                                TagId = 0,
                                DeviceId = model.DeviceId,
                                TagType = tag.TagType,
                                TagName = tag.TagName,
                                TagTopic = tag.TagTopic,
                                TagAddress = tag.TagAddress,
                                CalcMethod = tag.CalcMethod,
                                CalcExpression = tag.CalcExpression,
                                RwType = tag.RwType,
                                ValueType = tag.ValueType,
                                DefaultValue = tag.DefaultValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                        _DBContext.Tag.AddRange(modbusTcpTagList);
                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1040)
                    {
                        if (entity.ModbusRtuDevice.Station == 0)
                            throw new BusinessException("�˿ںŲ���Ϊ��");

                        var modbusRtu = new ModbusRtuDevice()
                        {
                            ModbusRtuDeviceId = 0,
                            DeviceId = model.DeviceId,
                            DtuId = entity.ModbusRtuDevice.DtuId,
                            Station = entity.ModbusRtuDevice.Station,
                        };
                        _DBContext.ModbusRtuDevice.Add(modbusRtu);
                        _DBContext.SaveChanges();

                        var modbusRtuTagTemplates = _DBContext.DeviceTagTmpl.Where(m => m.DeviceTypeId == entity.DeviceTypeId).ToList();
                        List<Tag> modbusRtuTagList = new List<Tag>();
                        foreach (var tag in modbusRtuTagTemplates)
                        {
                            modbusRtuTagList.Add(new Tag()
                            {
                                TagId = 0,
                                DeviceId = model.DeviceId,
                                TagType = tag.TagType,
                                TagName = tag.TagName,
                                TagTopic = tag.TagTopic,
                                TagAddress = tag.TagAddress,
                                CalcMethod = tag.CalcMethod,
                                CalcExpression = tag.CalcExpression,
                                RwType = tag.RwType,
                                ValueType = tag.ValueType,
                                DefaultValue = tag.DefaultValue,
                                UploadMethod = tag.UploadMethod,
                                Memo = tag.Memo
                            });
                        }
                        _DBContext.Tag.AddRange(modbusRtuTagList);
                        _DBContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 修改Device
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void UpdateDevice(DeviceDto entity)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var device = _DBContext.Device.FirstOrDefault(a => a.DeviceId == entity.DeviceId);
                    if (device == null)
                        throw new BusinessException("设备不存在");

                    device.ChannelId = entity.ChannelId;
                    device.DeviceTypeId = entity.DeviceTypeId;
                    device.DeviceName = entity.DeviceName;
                    device.DeviceModel = entity.DeviceModel;
                    device.DeviceSn = entity.DeviceSn;
                    device.IsEnable = entity.IsEnable;
                    device.Memo = entity.Memo;
                    _DBContext.SaveChanges();

                    if (entity.CommPortocol == 1010)
                    {
                        if (string.IsNullOrEmpty(entity.OpcUaDevice.EndpointUrl))
                            throw new BusinessException("Url");

                        var opcUaDevice = _DBContext.OpcUaDevice.FirstOrDefault(a => a.DeviceId == entity.DeviceId);
                        if (opcUaDevice == null)
                            throw new BusinessException("OpcUa设备不存在");

                        opcUaDevice.EnableEndpointUrl = entity.OpcUaDevice.EnableEndpointUrl;
                        opcUaDevice.EndpointUrl = entity.OpcUaDevice.EndpointUrl;
                        opcUaDevice.UserName = entity.OpcUaDevice.UserName;
                        opcUaDevice.Password = entity.OpcUaDevice.Password;
                        opcUaDevice.SecurityMode = entity.OpcUaDevice.SecurityMode;
                        opcUaDevice.AuthMode = entity.OpcUaDevice.AuthMode;
                        opcUaDevice.CertificateFile = entity.OpcUaDevice.CertificateFile;
                        opcUaDevice.PrivateKeyFile = entity.OpcUaDevice.PrivateKeyFile;
                        opcUaDevice.MaxNodesPerRead = entity.OpcUaDevice.MaxNodesPerRead;
                        opcUaDevice.EnableSubscription = entity.OpcUaDevice.EnableSubscription;
                        opcUaDevice.PublishingInterval = entity.OpcUaDevice.PublishingInterval;

                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1020)
                    {
                        var mqttDevice = _DBContext.MqttDevice.FirstOrDefault(a => a.DeviceId == device.DeviceId);
                        if (mqttDevice == null)
                            throw new BusinessException("Mqtt设备不存在");

                        mqttDevice.UserName = entity.MqttDevice.UserName;
                        mqttDevice.Password = entity.MqttDevice.Password;

                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1030)
                    {
                        if (entity.ModbusTcpDevice.Station == 0)
                            throw new BusinessException("ModbusTcp站号不存在");

                        var modbusTcpDevice = _DBContext.ModbusTcpDevice.FirstOrDefault(a => a.DeviceId == entity.DeviceId);
                        if (modbusTcpDevice == null)
                            throw new BusinessException("ModbusTcp设备不存在");

                        modbusTcpDevice.Station = entity.ModbusTcpDevice.Station;

                        _DBContext.SaveChanges();
                    }
                    else if (entity.CommPortocol == 1040)
                    {
                        if (entity.ModbusRtuDevice.Station == 0)
                            throw new BusinessException("ModbusRtu站号不存在");

                        var modbusRtuDevice = _DBContext.ModbusRtuDevice.FirstOrDefault(a => a.DeviceId == entity.DeviceId);
                        if (modbusRtuDevice == null)
                            throw new BusinessException("ModbusRtu设备不存在");

                        modbusRtuDevice.DtuId = entity.ModbusRtuDevice.DtuId;
                        modbusRtuDevice.Station = entity.ModbusRtuDevice.Station;

                        _DBContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteDeviceByID(int id)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var model = _DBContext.Device.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，无法删除");

                    // 删除标签
                    _DBContext.Tag.RemoveRange(_DBContext.Tag.Where(a => a.DeviceId == id));
                    _DBContext.SaveChanges();

                    // 删除OpcUa设备
                    _DBContext.OpcUaDevice.RemoveRange(_DBContext.OpcUaDevice.Where(a => a.DeviceId == id));
                    _DBContext.SaveChanges();

                    // 删除ModbusTcp设备
                    _DBContext.ModbusTcpDevice.RemoveRange(_DBContext.ModbusTcpDevice.Where(a => a.DeviceId == id));
                    _DBContext.SaveChanges();

                    // 删除ModbusRtu设备
                    _DBContext.ModbusRtuDevice.RemoveRange(_DBContext.ModbusRtuDevice.Where(a => a.DeviceId == id));
                    _DBContext.SaveChanges();

                    // 删除Mqtt设备
                    _DBContext.MqttDevice.RemoveRange(_DBContext.MqttDevice.Where(a => a.DeviceId == id));
                    _DBContext.SaveChanges();

                    _DBContext.Device.Remove(model);
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void DisableDevice(int id)
        {
            try
            {
                var model = _DBContext.Device.Find(id);
                if (model == null)
                    throw new BusinessException("设备不存在");

                model.IsEnable = false;
                _DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void EnableDevice(int id)
        {
            try
            {
                var model = _DBContext.Device.Find(id);
                if (model == null)
                    throw new BusinessException("�设备不存在������");

                model.IsEnable = true;
                _DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public DeviceDto GetDeviceByID(int id)
        {
            try
            {
                var query = from a in _DBContext.Device.AsNoTracking()
                            join b in _DBContext.Channel.AsNoTracking() on a.ChannelId equals b.ChannelId
                            join c in _DBContext.DeviceType.AsNoTracking() on a.DeviceTypeId equals c.DeviceTypeId
                            where a.DeviceId == id
                            select new DeviceDto
                            {
                                DeviceId = a.DeviceId,
                                ChannelId = a.ChannelId,
                                ChannelName = b.ChannelName,
                                DeviceTypeId = a.DeviceTypeId,
                                DeviceTypeName = c.DeviceTypeName,
                                CommPortocol = c.CommPortocol,
                                DeviceName = a.DeviceName,
                                DeviceModel = a.DeviceModel,
                                DeviceSn = a.DeviceSn,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                OpcUaDevice = (from aa in _DBContext.OpcUaDevice.AsNoTracking()
                                               where aa.DeviceId == a.DeviceId
                                               select new OpcUaDeviceDto
                                               {
                                                   OpcUaDeviceId = aa.OpcUaDeviceId,
                                                   DeviceId = aa.DeviceId,
                                                   EnableEndpointUrl = aa.EnableEndpointUrl,
                                                   EndpointUrl = aa.EndpointUrl,
                                                   UserName = aa.UserName,
                                                   Password = aa.Password,
                                                   SecurityMode = aa.SecurityMode,
                                                   AuthMode = aa.AuthMode,
                                                   CertificateFile = aa.CertificateFile,
                                                   PrivateKeyFile = aa.PrivateKeyFile,
                                                   MaxNodesPerRead = aa.MaxNodesPerRead,
                                                   EnableSubscription = aa.EnableSubscription,
                                                   PublishingInterval = aa.PublishingInterval,
                                               }).FirstOrDefault(),
                                ModbusTcpDevice = (from ba in _DBContext.ModbusTcpDevice.AsNoTracking()
                                                   where ba.DeviceId == a.DeviceId
                                                   select new ModbusTcpDeviceDto
                                                   {
                                                       ModbusTcpDeviceId = ba.ModbusTcpDeviceId,
                                                       DeviceId = ba.DeviceId,
                                                       Station = ba.Station,
                                                   }).FirstOrDefault(),
                                MqttDevice = (from ca in _DBContext.MqttDevice.AsNoTracking()
                                              where ca.DeviceId == a.DeviceId
                                              select new MqttDeviceDto
                                              {
                                                  MqttDeviceId = ca.MqttDeviceId,
                                                  DeviceId = ca.DeviceId,
                                                  UserName = ca.UserName,
                                                  Password = ca.Password,
                                              }).FirstOrDefault(),
                                ModbusRtuDevice = (from ea in _DBContext.ModbusRtuDevice.AsNoTracking()
                                                   where ea.DeviceId == a.DeviceId
                                                   select new ModbusRtuDeviceDto
                                                   {
                                                       ModbusRtuDeviceId = ea.ModbusRtuDeviceId,
                                                       DeviceId = ea.DeviceId,
                                                       DtuId = ea.DtuId,
                                                       Station = ea.Station,
                                                   }).FirstOrDefault()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("�设备不存在������");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<DeviceDto> GetDeviceList(QueryCondition queryCondition)
        {
            var query = from a in _DBContext.Device.AsNoTracking()
                        join b in _DBContext.Channel.AsNoTracking() on a.ChannelId equals b.ChannelId
                        join c in _DBContext.DeviceType.AsNoTracking() on a.DeviceTypeId equals c.DeviceTypeId
                        select new DeviceDto
                        {
                            DeviceId = a.DeviceId,
                            ChannelId = a.ChannelId,
                            ChannelName = b.ChannelName,
                            DeviceTypeId = a.DeviceTypeId,
                            DeviceTypeName = c.DeviceTypeName,
                            CommPortocol = c.CommPortocol,
                            DeviceName = a.DeviceName,
                            DeviceModel = a.DeviceModel,
                            DeviceSn = a.DeviceSn,
                            IsEnable = a.IsEnable,
                            Memo = a.Memo,
                            OpcUaDevice = (from aa in _DBContext.OpcUaDevice.AsNoTracking()
                                           where aa.DeviceId == a.DeviceId
                                           select new OpcUaDeviceDto
                                           {
                                               OpcUaDeviceId = aa.OpcUaDeviceId,
                                               DeviceId = aa.DeviceId,
                                               EnableEndpointUrl = aa.EnableEndpointUrl,
                                               EndpointUrl = aa.EndpointUrl,
                                               UserName = aa.UserName,
                                               Password = aa.Password,
                                               SecurityMode = aa.SecurityMode,
                                               AuthMode = aa.AuthMode,
                                               CertificateFile = aa.CertificateFile,
                                               PrivateKeyFile = aa.PrivateKeyFile,
                                               MaxNodesPerRead = aa.MaxNodesPerRead,
                                               EnableSubscription = aa.EnableSubscription,
                                               PublishingInterval = aa.PublishingInterval,
                                           }).FirstOrDefault(),
                            ModbusTcpDevice = (from ba in _DBContext.ModbusTcpDevice.AsNoTracking()
                                               where ba.DeviceId == a.DeviceId
                                               select new ModbusTcpDeviceDto
                                               {
                                                   ModbusTcpDeviceId = ba.ModbusTcpDeviceId,
                                                   DeviceId = ba.DeviceId,
                                                   Station = ba.Station,
                                               }).FirstOrDefault(),
                            MqttDevice = (from ca in _DBContext.MqttDevice.AsNoTracking()
                                          where ca.DeviceId == a.DeviceId
                                          select new MqttDeviceDto
                                          {
                                              MqttDeviceId = ca.MqttDeviceId,
                                              DeviceId = ca.DeviceId,
                                              UserName = ca.UserName,
                                              Password = ca.Password,
                                          }).FirstOrDefault(),
                            ModbusRtuDevice = (from ea in _DBContext.ModbusRtuDevice.AsNoTracking()
                                               where ea.DeviceId == a.DeviceId
                                               select new ModbusRtuDeviceDto
                                               {
                                                   ModbusRtuDeviceId = ea.ModbusRtuDeviceId,
                                                   DeviceId = ea.DeviceId,
                                                   DtuId = ea.DtuId,
                                                   Station = ea.Station,
                                               }).FirstOrDefault()
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region DeviceTagTmpl

        public void CreateDeviceTagTmpl(DeviceTagTmplDto entity)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    //�����设备不存在
                    var tagTmpl = new DeviceTagTmpl()
                    {
                        DeviceTagTmplId = 0,
                        TagType = entity.TagType,
                        TagName = entity.TagName,
                        TagTopic = entity.TagTopic,
                        TagAddress = entity.TagAddress,
                        CalcMethod = entity.CalcMethod,
                        CalcExpression = entity.CalcExpression,
                        RwType = entity.RwType,
                        ValueType = entity.ValueType,
                        DefaultValue = entity.DefaultValue,
                        UploadMethod = entity.UploadMethod,
                        Memo = entity.Memo
                    };
                    _DBContext.DeviceTagTmpl.Add(tagTmpl);
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateDeviceTagTmpl(DeviceTagTmplDto entity)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var model = _DBContext.DeviceTagTmpl.Find(entity.DeviceTagTmplId);
                    if (model == null)
                        throw new BusinessException("�设备不存在������");

                    model.TagType = entity.TagType;
                    model.TagName = entity.TagName;
                    model.TagTopic = entity.TagTopic;
                    model.TagAddress = entity.TagAddress;
                    model.CalcMethod = entity.CalcMethod;
                    model.CalcExpression = entity.CalcExpression;
                    model.RwType = entity.RwType;
                    model.ValueType = entity.ValueType;
                    model.DefaultValue = entity.DefaultValue;
                    model.UploadMethod = entity.UploadMethod;
                    model.Memo = entity.Memo;
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteDeviceTagTmplByID(int id)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var model = _DBContext.DeviceTagTmpl.Find(id);
                    if (model == null)
                        throw new BusinessException("�设备不存在������");

                    _DBContext.DeviceTagTmpl.Remove(model);
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public DeviceTagTmplDto GetDeviceTagTmplByID(int id)
        {
            try
            {
                var query = from a in _DBContext.DeviceTagTmpl
                            where a.DeviceTagTmplId == id
                            select new DeviceTagTmplDto
                            {
                                DeviceTagTmplId = a.DeviceTagTmplId,
                                TagType = a.TagType,
                                TagName = a.TagName,
                                TagTopic = a.TagTopic,
                                TagAddress = a.TagAddress,
                                CalcMethod = a.CalcMethod,
                                CalcExpression = a.CalcExpression,
                                RwType = a.RwType,
                                ValueType = a.ValueType,
                                DefaultValue = a.DefaultValue,
                                UploadMethod = a.UploadMethod,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("�设备不存在������");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<DeviceTagTmplDto> GetDeviceTagTmplList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DBContext.DeviceTagTmpl
                            select new DeviceTagTmplDto
                            {
                                DeviceTagTmplId = a.DeviceTagTmplId,
                                TagType = a.TagType,
                                TagName = a.TagName,
                                TagTopic = a.TagTopic,
                                TagAddress = a.TagAddress,
                                CalcMethod = a.CalcMethod,
                                CalcExpression = a.CalcExpression,
                                RwType = a.RwType,
                                ValueType = a.ValueType,
                                DefaultValue = a.DefaultValue,
                                UploadMethod = a.UploadMethod,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Tag

        public List<Core.EnumEntry<Core.TagType, int>> GetTagTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.TagType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.CalcMethod, int>> GetCalcMethodList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.CalcMethod, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.UploadMethod, int>> GetUploadMethodList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.UploadMethod, int>();
            }
            catch
            {
                throw;
            }
        }

        public void CreateTag(TagDto entity)
        {
            try
            {
                if (string.IsNullOrEmpty(entity.TagName))
                    throw new BusinessException("��λ��������Ϊ��");

                var temp = _DBContext.Tag.FirstOrDefault(m => m.DeviceId == entity.DeviceId && m.TagName == entity.TagName);
                if (temp != null)
                    throw new BusinessException("��λ���������ظ�");

                if (entity.TagType == 1)
                    throw new BusinessException("���������ϵͳ��λ");

                if (entity.TagType == 3)
                {
                    if (string.IsNullOrEmpty(entity.CalcExpression))
                        throw new BusinessException("������ʽ����Ϊ��");
                }

                if (entity.ValueType == 0)
                    throw new BusinessException("ֵ���Ͳ���Ϊ��");

                if (entity.RwType == 0)
                    throw new BusinessException("��д���Ͳ���Ϊ��");

                var model = new Tag()
                {
                    TagId = entity.TagId,
                    DeviceId = entity.DeviceId,
                    TagType = entity.TagType,
                    TagName = entity.TagName,
                    TagTopic = entity.TagTopic,
                    TagAddress = entity.TagAddress,
                    CalcMethod = entity.CalcMethod,
                    CalcExpression = entity.CalcExpression,
                    RwType = entity.RwType,
                    ValueType = entity.ValueType,
                    DefaultValue = entity.DefaultValue,
                    UploadMethod = entity.UploadMethod,
                    Memo = entity.Memo
                };
                _DBContext.Tag.Add(model);
                _DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 批量同步点位（按 DeviceId + TagName）：
        /// 1. 请求中不存在而数据库中存在 → 删除；
        /// 2. 请求中存在而数据库中不存在 → 添加；
        /// 3. 请求和数据库都存在 → 更新。
        /// </summary>
        public void CreateTagList(List<TagDto> entities)
        {
            try
            {
                using (var ts = _DBContext.Database.BeginTransaction())
                {
                    var i = 1;
                    foreach (var entity in entities)
                    {
                        if (string.IsNullOrEmpty(entity.DeviceName))
                            throw new BusinessException("第" + i + "行，DeviceName不可为空");

                        var device = _DBContext.Device.FirstOrDefault(a => a.DeviceName == entity.DeviceName);
                        if (device == null)
                            throw new BusinessException("第" + i + "行，DeviceName对应的Device不存在，请检查");

                        if (string.IsNullOrEmpty(entity.TagName))
                            throw new BusinessException("第" + i + "行，TagName不可为空");

                        if (entity.TagType == Core.TagType.Calculation.ToInt32())
                            if (string.IsNullOrEmpty(entity.CalcExpression))
                                throw new BusinessException("第" + i + "行为计算点位，CalcExpression不可为空");

                        if (entity.ValueType == 0)
                            throw new BusinessException("第" + i + "行，ValueType不可为空");

                        if (entity.RwType == 0)
                            throw new BusinessException("第" + i + "行，RwType不可为空");
                        i++;
                    }

                    foreach (var entity in entities)
                    {
                        var deviceId = 0;
                        if (entity.DeviceId > 0)
                        {
                            deviceId = entity.DeviceId;
                        }
                        else
                        {
                            var device = _DBContext.Device.FirstOrDefault(a => a.DeviceName == entity.DeviceName);
                            deviceId = device.DeviceId;
                        }
                        var existing = _DBContext.Tag.FirstOrDefault(m => m.DeviceId == deviceId && m.TagName == entity.TagName);

                        if (existing != null)
                        {
                            existing.TagType = entity.TagType;
                            existing.TagTopic = entity.TagTopic;
                            existing.TagAddress = entity.TagAddress;
                            existing.CalcMethod = entity.CalcMethod;
                            existing.CalcExpression = entity.CalcExpression;
                            existing.RwType = entity.RwType;
                            existing.ValueType = entity.ValueType;
                            existing.DefaultValue = entity.DefaultValue;
                            existing.UploadMethod = entity.UploadMethod;
                            existing.Memo = entity.Memo;
                        }
                        else
                        {
                            _DBContext.Tag.Add(new Tag()
                            {
                                TagId = 0,
                                DeviceId = deviceId,
                                TagType = entity.TagType,
                                TagName = entity.TagName,
                                TagTopic = entity.TagTopic,
                                TagAddress = entity.TagAddress,
                                CalcMethod = entity.CalcMethod,
                                CalcExpression = entity.CalcExpression,
                                RwType = entity.RwType,
                                ValueType = entity.ValueType,
                                DefaultValue = entity.DefaultValue,
                                UploadMethod = entity.UploadMethod,
                                Memo = entity.Memo
                            });
                        }
                    }
                    _DBContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateTag(TagDto entity)
        {
            try
            {
                var model = _DBContext.Tag.Find(entity.TagId);
                if (model == null)
                    throw new BusinessException("��λ������");

                if (string.IsNullOrEmpty(entity.TagName))
                    throw new BusinessException("��λ��������Ϊ��");

                var temp = _DBContext.Tag.FirstOrDefault(m => m.DeviceId == entity.DeviceId && m.TagId != entity.TagId && m.TagName == entity.TagName);
                if (temp != null)
                    throw new BusinessException("��λ���������ظ�");

                if (entity.TagType == 1)
                    throw new BusinessException("���������ϵͳ��λ");

                if (entity.TagType == 3)
                {
                    if (string.IsNullOrEmpty(entity.CalcExpression))
                        throw new BusinessException("������ʽ����Ϊ��");
                }

                if (entity.ValueType == 0)
                    throw new BusinessException("ֵ���Ͳ���Ϊ��");

                if (entity.RwType == 0)
                    throw new BusinessException("��д���Ͳ���Ϊ��");

                model.TagType = entity.TagType;
                model.TagName = entity.TagName;
                model.TagTopic = entity.TagTopic;
                model.TagAddress = entity.TagAddress;
                model.CalcMethod = entity.CalcMethod;
                model.CalcExpression = entity.CalcExpression;
                model.RwType = entity.RwType;
                model.ValueType = entity.ValueType;
                model.DefaultValue = entity.DefaultValue;
                model.UploadMethod = entity.UploadMethod;
                model.Memo = entity.Memo;

                _DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteTagByID(int id)
        {
            try
            {
                var model = _DBContext.Tag.Find(id);
                if (model == null)
                    throw new BusinessException("��λ������");

                _DBContext.Tag.Remove(model);
                _DBContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public TagDto GetTagByID(int id)
        {
            try
            {
                var query = from a in _DBContext.Tag.AsNoTracking()
                            where a.TagId == id
                            select new TagDto
                            {
                                TagId = a.TagId,
                                DeviceId = a.DeviceId,
                                TagType = a.TagType,
                                TagName = a.TagName,
                                TagTopic = a.TagTopic,
                                TagAddress = a.TagAddress,
                                CalcMethod = a.CalcMethod,
                                CalcExpression = a.CalcExpression,
                                RwType = a.RwType,
                                ValueType = a.ValueType,
                                DefaultValue = a.DefaultValue,
                                UploadMethod = a.UploadMethod,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���鲻����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<TagDto> GetTagList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DBContext.Tag.AsNoTracking()
                            join b in _DBContext.Device.AsNoTracking() on a.DeviceId equals b.DeviceId
                            join c in _DBContext.Channel.AsNoTracking() on b.ChannelId equals c.ChannelId
                            select new TagDto
                            {
                                TagId = a.TagId,
                                DeviceId = a.DeviceId,
                                ChannelName = c.ChannelName,
                                DeviceName = b.DeviceName,
                                TagType = a.TagType,
                                TagName = a.TagName,
                                TagTopic = a.TagTopic,
                                TagAddress = a.TagAddress,
                                CalcMethod = a.CalcMethod,
                                CalcExpression = a.CalcExpression,
                                RwType = a.RwType,
                                ValueType = a.ValueType,
                                DefaultValue = a.DefaultValue,
                                UploadMethod = a.UploadMethod,
                                Memo = a.Memo,
                                TagFullName = a.TagTopic == "" ? (c.ChannelName + "." + b.DeviceName + "." + a.TagName) : (c.ChannelName + "." + b.DeviceName + "." + a.TagTopic + "." + a.TagName)
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
    }
}
