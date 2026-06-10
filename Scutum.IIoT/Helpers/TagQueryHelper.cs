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
        private readonly IDbContextFactory<ScutumContext> _dbContextFactory;

        public TagQueryHelper(IDbContextFactory<ScutumContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        /// <summary>
        /// 获取 OpcUa 设备Tag 列表
        /// </summary>
        public List<Data.Dtos.TagDto> GetOpcUaDeviceTags()
        {
            using var db = _dbContextFactory.CreateDbContext();
            return (from a in db.OpcUaDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in db.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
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
            using var db = _dbContextFactory.CreateDbContext();
            return (from a in db.ModbusTcpDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in db.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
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
            using var db = _dbContextFactory.CreateDbContext();
            return (from a in db.MqttDevice.AsNoTracking()
                        .Include(m => m.Device).ThenInclude(m => m.Channel)
                    join b in db.Tag.AsNoTracking() on a.DeviceId equals b.DeviceId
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
