namespace Scutum.Data.Dtos;

public partial class DeviceTypeDto
{
    public int DeviceTypeId { get; set; }

    public int ChannelType { get; set; }

    public string DeviceTypeCode { get; set; }

    public string DeviceTypeName { get; set; }

    public int CommPortocol { get; set; }

    public string Manufacturer { get; set; }

    public string Memo { get; set; }
}
