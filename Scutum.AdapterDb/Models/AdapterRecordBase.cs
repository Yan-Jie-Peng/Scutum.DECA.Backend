namespace Scutum.AdapterDb.Models;

public abstract class AdapterRecordBase : IAdapterRecord
{
    public int Id { get; set; }
    public DateTime RcdTimestamp { get; set; }
    public int RcdStatus { get; set; }
    public string RcdInfo { get; set; } = string.Empty;
}
