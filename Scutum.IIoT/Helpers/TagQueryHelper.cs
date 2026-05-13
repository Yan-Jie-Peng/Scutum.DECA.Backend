using Microsoft.EntityFrameworkCore;
using Scutum.Data.Models;

namespace Scutum.IIoT.Helpers
{
    /// <summary>
    /// Tag 查询帮助类
    /// 提取公共Tag 查询逻辑
    /// </summary>
    public class TagQueryHelper
    {
        private readonly ScutumContext _dbContext;

        public TagQueryHelper(ScutumContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 获取 OpcUa 设备Tag 列表
        /// </summary>
        public List<Data.Dtos.TagDto> GetOpcUaDeviceTags()
        {
            return (from a in _dbContext.OpcUaDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in _dbContext.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
                    where a.Device.IsEnable
                    select MapToTagDto(b, a.Device.Channel.ChannelName, a.Device.DeviceName, a.Device.DeviceSn,
                        b.TagName,
                        string.IsNullOrEmpty(b.TagTopic) ? $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagName}" : $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagTopic}.{b.TagName}",
                        null)
                   ).ToList();
        }

        /// <summary>
        /// 获取 ModbusTcp 设备Tag 列表
        /// </summary>
        public List<Data.Dtos.TagDto> GetModbusTcpDeviceTags()
        {
            return (from a in _dbContext.ModbusTcpDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in _dbContext.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
                    where a.Device.IsEnable
                    select MapToTagDto(b, a.Device.Channel.ChannelName, a.Device.DeviceName, a.Device.DeviceSn,
                    b.TagName,
                    string.IsNullOrEmpty(b.TagTopic) ? $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagName}" : $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagTopic}.{b.TagName}",
                        null)
                   ).ToList();
        }

        /// <summary>
        /// 获取 Mqtt 设备Tag 列表
        /// </summary>
        public List<Data.Dtos.TagDto> GetMqttDeviceTags()
        {
            return (from a in _dbContext.MqttDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in _dbContext.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
                    where a.Device.IsEnable
                    select MapToTagDto(b, a.Device.Channel.ChannelName, a.Device.DeviceName, a.Device.DeviceSn,
                    b.TagName,
                    string.IsNullOrEmpty(b.TagTopic) ? $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagName}" : $"{a.Device.Channel.ChannelName}.{a.Device.DeviceName}.{b.TagTopic}.{b.TagName}",
                        null)
                   ).ToList();
        }

        /// <summary>
        /// Model 映射 Dto
        /// </summary>
        private static Data.Dtos.TagDto MapToTagDto(
            Data.Models.Tag tag,
            string channelName,
            string deviceName,
            string deviceSn,
            string tagName,
            string tagFullName,
            string realtimeValue)
        {
            return new Data.Dtos.TagDto
            {
                TagId = tag.TagId,
                DeviceId = tag.DeviceId,
                TagType = tag.TagType,
                TagName = tagName,
                TagTopic = tag.TagTopic,
                TagAddress = tag.TagAddress,
                CalcMethod = tag.CalcMethod,
                CalcExpression = tag.CalcExpression,
                RwType = tag.RwType,
                ValueType = tag.ValueType,
                DefaultValue = tag.DefaultValue,
                RealtimeValue = realtimeValue,
                UploadMethod = tag.UploadMethod,
                Memo = tag.Memo,
                ChannelName = channelName,
                DeviceName = deviceName,
                DeviceSn = deviceSn,
                TagFullName = tagFullName,
            };
        }

    }
}
