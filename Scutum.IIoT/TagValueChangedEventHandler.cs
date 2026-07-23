using Scutum.Data.Dtos;

namespace Scutum.IIoT
{
    /// <summary>
    /// 南向采集 Tag 值变化回调（IIoT 内部：SBI → DataSupervisor）。
    /// </summary>
    public delegate void TagValueChangedEventHandler(List<TagDto> tagItems);
}
