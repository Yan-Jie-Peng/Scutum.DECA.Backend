using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备数据标记
/// </summary>
public partial class TagDto : ICloneable
{
    /// <summary>
    /// 标记Id
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 设备Id
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// 标记类型
    /// </summary>
    public int TagType { get; set; }

    /// <summary>
    /// 通道名称
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string DeviceName { get; set; }

    /// <summary>
    /// 设备序列号
    /// </summary>
    public string DeviceSn { get; set; }

    /// <summary>
    /// 标记名称
    /// </summary>
    public string TagName { get; set; }

    /// <summary>
    /// 标记主题
    /// </summary>
    public string TagTopic { get; set; }

    /// <summary>
    /// 标记地址
    /// </summary>
    public string TagAddress { get; set; }

    /// <summary>
    /// 计算方法
    /// </summary>
    public int CalcMethod { get; set; }

    /// <summary>
    /// 计算表达式
    /// </summary>
    public string CalcExpression { get; set; }

    /// <summary>
    /// 读写类型
    /// </summary>
    public int RwType { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string DefaultValue { get; set; }

    /// <summary>
    /// 实时值
    /// </summary>
    public string RealtimeValue { get; set; }

    /// <summary>
    /// 上传方式
    /// </summary>
    public int UploadMethod { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// 标记全名
    /// </summary>
    public string TagFullName { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateTime { get; set; }

    /// <summary>
    /// 浅表克隆当前标记对象
    /// </summary>
    public object Clone()
    {
        return this.MemberwiseClone();
    }
}
