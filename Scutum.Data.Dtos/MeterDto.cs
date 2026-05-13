using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MeterDto
{
    public int MeterId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public int PhysicalModelType { get; set; }

    public int PhysicalModelId { get; set; }

    public string PhysicalModelCode { get; set; }

    public string PhysicalModelName { get; set; }

    public int? SupplierId { get; set; }

    public string SupplierCode { get; set; }

    public string SupplierName { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public string DigitalEntityTypeCode { get; set; }

    public string DigitalEntityTypeName { get; set; }

    public string DigitalEntityTypeIcon { get; set; }

    public int DigitalEntityId { get; set; }

    public string MeterCode { get; set; }

    public string MeterName { get; set; }

    public bool IsManual { get; set; }

    public bool IsVirtual { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EnergyStageMeterDto> EnergyStageMeter { get; set; } = new List<EnergyStageMeterDto>();

    public virtual ICollection<MeterNodeDto> MeterNode { get; set; } = new List<MeterNodeDto>();

    public virtual ICollection<MeterToSupplierDto> MeterToSupplier { get; set; } = new List<MeterToSupplierDto>();

    public virtual ICollection<DigitalEntityParamItemDto> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItemDto>();

    public virtual ICollection<DigitalEntityPropItemDto> DigitalEntityPropItem { get; set; } = new List<DigitalEntityPropItemDto>();
}

public partial class MeterNodeDto
{
    public int Id { get; set; }

    public int CurrentMeterId { get; set; }

    public string CurrentMeterName { get; set; }

    public int ParentMeterId { get; set; }

    public string ParentMeterName { get; set; }
}
