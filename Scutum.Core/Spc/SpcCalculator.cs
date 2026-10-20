using System;
using System.Collections.Generic;
using System.Linq;

namespace Scutum.Core.Spc
{
    /// <summary>
    /// I-MR（单值-移动极差）控制图与过程能力计算。界面可称 X̄-R。
    /// </summary>
    public static class SpcCalculator
    {
        public const decimal E2 = 2.66m;
        public const decimal D4 = 3.267m;
        public const decimal D2 = 1.128m;

        public static SpcAnalysisResult Analyze(
            IReadOnlyList<SpcSamplePoint> samples,
            decimal? lsl,
            decimal? usl,
            int histogramBinCount = 12)
        {
            var result = new SpcAnalysisResult
            {
                Lsl = lsl,
                Usl = usl,
                Points = samples?.ToList() ?? new List<SpcSamplePoint>()
            };

            var n = result.Points.Count;
            result.TotalCount = n;

            if (n == 0)
            {
                result.SpecificationRangeText = FormatSpecRange(lsl, usl);
                return result;
            }

            var values = result.Points.Select(p => p.Value).ToList();
            var mean = values.Average();
            result.Mean = mean;

            var qualified = 0;
            foreach (var v in values)
            {
                if (IsWithinSpec(v, lsl, usl))
                    qualified++;
            }
            result.QualifiedCount = qualified;
            result.UnqualifiedCount = n - qualified;
            result.DefectRate = n == 0 ? 0 : Math.Round((decimal)result.UnqualifiedCount / n, 4);
            result.SpecificationRangeText = FormatSpecRange(lsl, usl);

            if (n < 2)
            {
                result.XBarChart = new SpcControlChartSeries
                {
                    Points = result.Points.Select((p, i) => new SpcChartPoint
                    {
                        Index = i + 1,
                        InspOrderId = p.InspOrderId,
                        Value = p.Value,
                        Time = p.Time
                    }).ToList()
                };
                result.RChart = new SpcControlChartSeries();
                result.Histogram = BuildHistogram(values, mean, null, lsl, usl, histogramBinCount);
                return result;
            }

            var movingRanges = new List<decimal>();
            for (var i = 1; i < n; i++)
                movingRanges.Add(Math.Abs(values[i] - values[i - 1]));

            var mrBar = movingRanges.Average();
            var sigmaWithin = mrBar / D2;
            var variance = values.Sum(v => (v - mean) * (v - mean)) / (n - 1);
            var sigmaOverall = (decimal)Math.Sqrt((double)variance);

            result.XBarChart = new SpcControlChartSeries
            {
                Cl = mean,
                Ucl = mean + E2 * mrBar,
                Lcl = mean - E2 * mrBar,
                Points = result.Points.Select((p, i) => new SpcChartPoint
                {
                    Index = i + 1,
                    InspOrderId = p.InspOrderId,
                    Value = p.Value,
                    Time = p.Time
                }).ToList()
            };

            result.RChart = new SpcControlChartSeries
            {
                Cl = mrBar,
                Ucl = D4 * mrBar,
                Lcl = 0,
                Points = movingRanges.Select((mr, i) => new SpcChartPoint
                {
                    Index = i + 2,
                    InspOrderId = result.Points[i + 1].InspOrderId,
                    Value = mr,
                    Time = result.Points[i + 1].Time
                }).ToList()
            };

            result.Capability = BuildCapability(mean, sigmaWithin, sigmaOverall, lsl, usl);
            result.Histogram = BuildHistogram(values, mean, sigmaOverall, lsl, usl, histogramBinCount);
            return result;
        }

        public static bool IsWithinSpec(decimal value, decimal? lsl, decimal? usl)
        {
            if (lsl.HasValue && value < lsl.Value)
                return false;
            if (usl.HasValue && value > usl.Value)
                return false;
            return true;
        }

        public static string FormatSpecRange(decimal? lsl, decimal? usl)
        {
            if (!lsl.HasValue && !usl.HasValue)
                return "—";
            var left = lsl.HasValue ? lsl.Value.ToString("G") : "—";
            var right = usl.HasValue ? usl.Value.ToString("G") : "—";
            return $"{left} ~ {right}";
        }

        private static SpcCapabilityIndices BuildCapability(
            decimal mean,
            decimal sigmaWithin,
            decimal sigmaOverall,
            decimal? lsl,
            decimal? usl)
        {
            var cap = new SpcCapabilityIndices();
            if (sigmaWithin > 0 && lsl.HasValue && usl.HasValue)
            {
                cap.Cp = (usl.Value - lsl.Value) / (6 * sigmaWithin);
                cap.Cpk = Math.Min(usl.Value - mean, mean - lsl.Value) / (3 * sigmaWithin);
            }
            else if (sigmaWithin > 0)
            {
                if (usl.HasValue)
                    cap.Cpk = (usl.Value - mean) / (3 * sigmaWithin);
                if (lsl.HasValue)
                {
                    var cpu = (mean - lsl.Value) / (3 * sigmaWithin);
                    cap.Cpk = cap.Cpk.HasValue ? Math.Min(cap.Cpk.Value, cpu) : cpu;
                }
            }

            if (sigmaOverall > 0 && lsl.HasValue && usl.HasValue)
            {
                cap.Pp = (usl.Value - lsl.Value) / (6 * sigmaOverall);
                cap.Ppk = Math.Min(usl.Value - mean, mean - lsl.Value) / (3 * sigmaOverall);
            }
            else if (sigmaOverall > 0)
            {
                if (usl.HasValue)
                    cap.Ppk = (usl.Value - mean) / (3 * sigmaOverall);
                if (lsl.HasValue)
                {
                    var ppu = (mean - lsl.Value) / (3 * sigmaOverall);
                    cap.Ppk = cap.Ppk.HasValue ? Math.Min(cap.Ppk.Value, ppu) : ppu;
                }
            }

            return RoundCapability(cap);
        }

        private static SpcCapabilityIndices RoundCapability(SpcCapabilityIndices cap)
        {
            return new SpcCapabilityIndices
            {
                Cp = Round4(cap.Cp),
                Cpk = Round4(cap.Cpk),
                Pp = Round4(cap.Pp),
                Ppk = Round4(cap.Ppk)
            };
        }

        private static decimal? Round4(decimal? v) =>
            v.HasValue ? Math.Round(v.Value, 4) : null;

        private static SpcHistogramData BuildHistogram(
            List<decimal> values,
            decimal mean,
            decimal? sigmaOverall,
            decimal? lsl,
            decimal? usl,
            int binCount)
        {
            var hist = new SpcHistogramData { Lsl = lsl, Usl = usl };
            if (values.Count == 0 || binCount < 1)
                return hist;

            var min = values.Min();
            var max = values.Max();
            if (lsl.HasValue) min = Math.Min(min, lsl.Value);
            if (usl.HasValue) max = Math.Max(max, usl.Value);
            if (min == max)
            {
                min -= 0.5m;
                max += 0.5m;
            }

            var width = (max - min) / binCount;
            if (width <= 0) width = 1;

            var bins = new List<SpcHistogramBin>();
            for (var i = 0; i < binCount; i++)
            {
                var from = min + width * i;
                var to = i == binCount - 1 ? max : min + width * (i + 1);
                var center = (from + to) / 2;
                var count = values.Count(v =>
                    i == binCount - 1
                        ? v >= from && v <= to
                        : v >= from && v < to);
                bins.Add(new SpcHistogramBin
                {
                    From = from,
                    To = to,
                    Center = center,
                    Count = count
                });
            }
            hist.Bins = bins;

            if (sigmaOverall.HasValue && sigmaOverall.Value > 0)
            {
                var sigma = (double)sigmaOverall.Value;
                var mu = (double)mean;
                var scale = values.Count * (double)width;
                hist.NormalCurve = bins.Select(b =>
                {
                    var x = (double)b.Center;
                    var density = (1.0 / (sigma * Math.Sqrt(2 * Math.PI))) *
                                  Math.Exp(-Math.Pow(x - mu, 2) / (2 * sigma * sigma));
                    return new SpcCurvePoint
                    {
                        X = b.Center,
                        Y = (decimal)(density * scale)
                    };
                }).ToList();
            }

            return hist;
        }
    }

    public class SpcSamplePoint
    {
        public int InspOrderId { get; set; }
        public decimal Value { get; set; }
        public DateTime? Time { get; set; }
    }

    public class SpcAnalysisResult
    {
        public int TotalCount { get; set; }
        public int QualifiedCount { get; set; }
        public int UnqualifiedCount { get; set; }
        public decimal DefectRate { get; set; }
        public decimal? Lsl { get; set; }
        public decimal? Usl { get; set; }
        public string SpecificationRangeText { get; set; }
        public decimal? Mean { get; set; }
        public List<SpcSamplePoint> Points { get; set; } = new();
        public SpcControlChartSeries XBarChart { get; set; } = new();
        public SpcControlChartSeries RChart { get; set; } = new();
        public SpcHistogramData Histogram { get; set; } = new();
        public SpcCapabilityIndices Capability { get; set; } = new();
    }

    public class SpcControlChartSeries
    {
        public decimal? Ucl { get; set; }
        public decimal? Cl { get; set; }
        public decimal? Lcl { get; set; }
        public List<SpcChartPoint> Points { get; set; } = new();
    }

    public class SpcChartPoint
    {
        public int Index { get; set; }
        public int InspOrderId { get; set; }
        public decimal Value { get; set; }
        public DateTime? Time { get; set; }
    }

    public class SpcHistogramData
    {
        public decimal? Lsl { get; set; }
        public decimal? Usl { get; set; }
        public List<SpcHistogramBin> Bins { get; set; } = new();
        public List<SpcCurvePoint> NormalCurve { get; set; } = new();
    }

    public class SpcHistogramBin
    {
        public decimal From { get; set; }
        public decimal To { get; set; }
        public decimal Center { get; set; }
        public int Count { get; set; }
    }

    public class SpcCurvePoint
    {
        public decimal X { get; set; }
        public decimal Y { get; set; }
    }

    public class SpcCapabilityIndices
    {
        public decimal? Cp { get; set; }
        public decimal? Cpk { get; set; }
        public decimal? Pp { get; set; }
        public decimal? Ppk { get; set; }
    }
}
