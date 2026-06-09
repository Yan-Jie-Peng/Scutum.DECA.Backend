namespace Scutum.Data.Dtos;

public class EqFailureDto
{
    public int EqFailureId { get; set; }

    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public string EqFailureCode { get; set; }

    public string EqFailureName { get; set; }

    public int EqFailureSeverity { get; set; }

    public string Memo { get; set; }
}
