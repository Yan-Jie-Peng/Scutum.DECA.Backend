using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyConsManualRecordDto
{
    public int EnergyConsManualRecordId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public int? EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public DateTime RecordDateTime { get; set; }

    public decimal InputValue { get; set; }

    public int UnitId { get; set; }

    public string UnitCode { get; set; }

    public string UnitName { get; set; }

    public string DataCategory { get; set; }

    public string DataSource { get; set; }

    public string FilePath { get; set; }

    public string InstrumentCorrectionGrade { get; set; }

    public string Memo { get; set; }
}
