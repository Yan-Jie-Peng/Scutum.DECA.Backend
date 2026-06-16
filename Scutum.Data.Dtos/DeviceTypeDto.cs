namespace Scutum.Data.Dtos;

/// <summary>
/// 设备类型
/// </summary>
public partial class DeviceTypeDto
{
    /// <summary>
    /// 设备类型主键
    /// </summary>
    public int DeviceTypeId { get; set; }

    /// <summary>
    /// 通道类型（Serial、TCP/IP）
    /// </summary>
    public int ChannelType { get; set; }

    /// <summary>
    /// 设备类型编号
    /// </summary>
    public string DeviceTypeCode { get; set; }

    /// <summary>
    /// 设备类型名称
    /// </summary>
    public string DeviceTypeName { get; set; }

    /// <summary>
    /// 通信协议
    /// </summary>
    public int CommPortocol { get; set; }

    /// <summary>
    /// 制造商
    /// </summary>
    public string Manufacturer { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
