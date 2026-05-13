namespace Scutum.Data.Dtos;

public partial class InventoryClassDto
{
    public int InventoryClassId { get; set; }

    public string InventoryClassCode { get; set; }

    public string InventoryClassName { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }
}
