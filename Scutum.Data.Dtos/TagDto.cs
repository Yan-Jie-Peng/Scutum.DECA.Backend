using System;

namespace Scutum.Data.Dtos;

public partial class TagDto : ICloneable
{
    public int TagId { get; set; }

    public int DeviceId { get; set; }

    public int TagType { get; set; }

    public string ChannelName { get; set; }

    public string DeviceName { get; set; }

    public string DeviceSn { get; set; }

    public string TagName { get; set; }

    public string TagTopic { get; set; }

    public string TagAddress { get; set; }

    public int CalcMethod { get; set; }

    public string CalcExpression { get; set; }

    public int RwType { get; set; }

    public int ValueType { get; set; }

    public string DefaultValue { get; set; }

    public string RealtimeValue { get; set; }

    public int UploadMethod { get; set; }

    public string Memo { get; set; }

    public string Status { get; set; }

    public string TagFullName { get; set; }

    public DateTime LastUpdateTime { get; set; }

    public object Clone()
    {
        return this.MemberwiseClone();
    }
}
