namespace Scutum.Data.Dtos;

public class EqFailureDto
{
    public int EqFailureId { get; set; }

    public string FailureCode { get; set; }

    public string FailureName { get; set; }

    public int? EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public int Severity { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }
}
