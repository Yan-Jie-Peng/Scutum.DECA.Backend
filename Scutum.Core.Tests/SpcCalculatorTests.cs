using System.Collections.Generic;
using Scutum.Core.Spc;
using Xunit;

namespace Scutum.Core.Tests
{
    public class SpcCalculatorTests
    {
        [Fact]
        public void Analyze_Empty_ReturnsZeros()
        {
            var r = SpcCalculator.Analyze(new List<SpcSamplePoint>(), 49.5m, 50.5m);
            Assert.Equal(0, r.TotalCount);
            Assert.Null(r.XBarChart.Ucl);
            Assert.Null(r.Capability.Cp);
        }

        [Fact]
        public void Analyze_SinglePoint_NoControlLimits()
        {
            var samples = new List<SpcSamplePoint>
            {
                new() { InspOrderId = 1, Value = 50.0m }
            };
            var r = SpcCalculator.Analyze(samples, 49.5m, 50.5m);
            Assert.Equal(1, r.TotalCount);
            Assert.Equal(1, r.QualifiedCount);
            Assert.Null(r.XBarChart.Ucl);
            Assert.Null(r.Capability.Cpk);
        }

        [Fact]
        public void Analyze_MultiPoints_ComputesImrAndCapability()
        {
            var samples = new List<SpcSamplePoint>
            {
                new() { InspOrderId = 1, Value = 50.0m },
                new() { InspOrderId = 2, Value = 50.2m },
                new() { InspOrderId = 3, Value = 49.8m },
                new() { InspOrderId = 4, Value = 50.1m },
            };
            var r = SpcCalculator.Analyze(samples, 49.5m, 50.5m);
            Assert.Equal(4, r.TotalCount);
            Assert.Equal(4, r.QualifiedCount);
            Assert.NotNull(r.XBarChart.Ucl);
            Assert.NotNull(r.XBarChart.Cl);
            Assert.NotNull(r.XBarChart.Lcl);
            Assert.Equal(3, r.RChart.Points.Count);
            Assert.Equal(0m, r.RChart.Lcl);
            Assert.NotNull(r.Capability.Cp);
            Assert.NotNull(r.Capability.Cpk);
            Assert.True(r.Capability.Cp > 0);
        }

        [Fact]
        public void Analyze_OutOfSpec_CountsUnqualified()
        {
            var samples = new List<SpcSamplePoint>
            {
                new() { InspOrderId = 1, Value = 50.0m },
                new() { InspOrderId = 2, Value = 50.8m },
            };
            var r = SpcCalculator.Analyze(samples, 49.5m, 50.5m);
            Assert.Equal(1, r.QualifiedCount);
            Assert.Equal(1, r.UnqualifiedCount);
            Assert.Equal(0.5m, r.DefectRate);
        }

        [Fact]
        public void IsWithinSpec_OneSided()
        {
            Assert.True(SpcCalculator.IsWithinSpec(50m, null, 50.5m));
            Assert.False(SpcCalculator.IsWithinSpec(50.6m, null, 50.5m));
            Assert.True(SpcCalculator.IsWithinSpec(50m, 49.5m, null));
            Assert.False(SpcCalculator.IsWithinSpec(49m, 49.5m, null));
        }
    }
}
