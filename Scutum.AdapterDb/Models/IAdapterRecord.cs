namespace Scutum.AdapterDb.Models;

public interface IAdapterRecord
{
    int Id { get; set; }
    DateTime RcdTimestamp { get; set; }
    int RcdStatus { get; set; }
    string RcdInfo { get; set; }
}
