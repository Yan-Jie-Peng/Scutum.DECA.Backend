using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public class SpcAnalysisReportDto
    {
        public SpcSummaryDto Summary { get; set; } = new();
        public SpcControlChartDto XBarChart { get; set; } = new();
        public SpcControlChartDto RChart { get; set; } = new();
        public SpcHistogramDto Histogram { get; set; } = new();
        public SpcCapabilityDto Capability { get; set; } = new();
        public SpcReportMetaDto Meta { get; set; } = new();
    }

    public class SpcSummaryDto
    {
        public int TotalCount { get; set; }
        public int QualifiedCount { get; set; }
        public int UnqualifiedCount { get; set; }
        public decimal DefectRate { get; set; }
        public decimal? Lsl { get; set; }
        public decimal? Usl { get; set; }
        public string SpecificationRange { get; set; }
    }

    public class SpcControlChartDto
    {
        public decimal? Ucl { get; set; }
        public decimal? Cl { get; set; }
        public decimal? Lcl { get; set; }
        public List<SpcChartPointDto> Points { get; set; } = new();
    }

    public class SpcChartPointDto
    {
        public int Index { get; set; }
        public int InspOrderId { get; set; }
        public decimal Value { get; set; }
        public DateTime? Time { get; set; }
    }

    public class SpcHistogramDto
    {
        public decimal? Lsl { get; set; }
        public decimal? Usl { get; set; }
        public List<SpcHistogramBinDto> Bins { get; set; } = new();
        public List<SpcCurvePointDto> NormalCurve { get; set; } = new();
    }

    public class SpcHistogramBinDto
    {
        public decimal From { get; set; }
        public decimal To { get; set; }
        public decimal Center { get; set; }
        public int Count { get; set; }
    }

    public class SpcCurvePointDto
    {
        public decimal X { get; set; }
        public decimal Y { get; set; }
    }

    public class SpcCapabilityDto
    {
        public decimal? Cp { get; set; }
        public decimal? Cpk { get; set; }
        public decimal? Pp { get; set; }
        public decimal? Ppk { get; set; }
    }

    public class SpcReportMetaDto
    {
        public int? SipId { get; set; }
        public string SipVersion { get; set; }
        public int SipInspItemId { get; set; }
        public string InspItemName { get; set; }
        public string UnitSymbol { get; set; }
    }

    public class SpcSipInspItemOptionDto
    {
        public int SipInspItemId { get; set; }
        public int SipId { get; set; }
        public string SipVersion { get; set; }
        public string InspItemName { get; set; }
        public string LslValue { get; set; }
        public string UslValue { get; set; }
        public string UnitSymbol { get; set; }
        public int ValuePrecision { get; set; }
    }
}
