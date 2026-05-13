using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EqDto
{
    public int EqId { get; set; }

    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public int DigitalEntityId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public string DigitalEntityTypeCode { get; set; }

    public string DigitalEntityTypeName { get; set; }

    public string DigitalEntityTypeIcon { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public string EqBrand { get; set; }

    public string EqSpec { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    public int AreaId { get; set; }

    public int WorkCenterId { get; set; }

    public int WorkUnitId {  get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }

    public bool IsHost { get; set; }

    public virtual ICollection<AttachmentDto> EqImage { get; set; } = new List<AttachmentDto>();
}


