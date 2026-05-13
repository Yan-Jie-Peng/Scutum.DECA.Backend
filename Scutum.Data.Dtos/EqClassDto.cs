namespace Scutum.Data.Dtos;

public partial class EqClassDto
{
    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }
}
