using System;
using Scutum.Core;
using Xunit;

namespace Scutum.Core.Tests
{
    public class EqMaintCycleScheduleTests
    {
        private static readonly int Daily = (int)EqMaintCycleType.Daily;
        private static readonly int Weekly = (int)EqMaintCycleType.Weekly;
        private static readonly int Monthly = (int)EqMaintCycleType.Monthly;
        private static readonly int Quarterly = (int)EqMaintCycleType.Quarterly;
        private static readonly int Yearly = (int)EqMaintCycleType.Yearly;
        private static readonly int None = (int)EqMaintCycleType.None;

        [Theory]
        [InlineData("07:15,19:45", 7, 15, true)]
        [InlineData("07:15,19:45", 19, 45, true)]
        [InlineData("07:15,19:45", 7, 16, false)]
        [InlineData("7:15", 7, 15, true)]
        [InlineData(" 07:15 , 19:45 ", 19, 45, true)]
        public void Daily_MatchesEachClockTime(string cycleValue, int hour, int minute, bool expected)
        {
            var now = new DateTime(2026, 11, 22, hour, minute, 30);

            Assert.Equal(expected, EqMaintCycleSchedule.IsDue(Daily, cycleValue, now));
        }

        [Fact]
        public void Weekly_MatchesMondayAndFriday()
        {
            Assert.True(EqMaintCycleSchedule.IsDue(Weekly, "1-7:15,5-7:15", new DateTime(2026, 11, 23, 7, 15, 0)));
            Assert.True(EqMaintCycleSchedule.IsDue(Weekly, "1-7:15,5-7:15", new DateTime(2026, 11, 27, 7, 15, 0)));
            Assert.False(EqMaintCycleSchedule.IsDue(Weekly, "1-7:15,5-7:15", new DateTime(2026, 11, 24, 7, 15, 0)));
            Assert.True(EqMaintCycleSchedule.IsDue(Weekly, "7-7:15", new DateTime(2026, 11, 22, 7, 15, 0)));
        }

        [Fact]
        public void Monthly_MatchesConfiguredDays()
        {
            Assert.True(EqMaintCycleSchedule.IsDue(Monthly, "1-07:15,15-07:15", new DateTime(2026, 11, 1, 7, 15, 0)));
            Assert.True(EqMaintCycleSchedule.IsDue(Monthly, "1-07:15,15-07:15", new DateTime(2026, 11, 15, 7, 15, 0)));
            Assert.False(EqMaintCycleSchedule.IsDue(Monthly, "1-07:15,15-07:15", new DateTime(2026, 11, 2, 7, 15, 0)));
        }

        [Theory]
        [InlineData(2026, 1, 1, "上-1-7:15,下-1-7:15", true)]
        [InlineData(2026, 3, 1, "上-1-7:15,下-1-7:15", true)]
        [InlineData(2026, 2, 1, "上-1-7:15,下-1-7:15", false)]
        [InlineData(2026, 2, 1, "中-1-7:15", true)]
        [InlineData(2026, 4, 1, "上-1-7:15", true)]
        [InlineData(2026, 5, 1, "中-1-7:15", true)]
        [InlineData(2026, 6, 1, "下-1-7:15", true)]
        [InlineData(2026, 12, 1, "下-1-7:15", true)]
        [InlineData(2026, 10, 1, "上-1-7:15", true)]
        public void Quarterly_UsesMonthPositionInsideQuarter(int year, int month, int day, string cycleValue, bool expected)
        {
            var now = new DateTime(year, month, day, 7, 15, 0);

            Assert.Equal(expected, EqMaintCycleSchedule.IsDue(Quarterly, cycleValue, now));
        }

        [Fact]
        public void Yearly_MatchesMonthAndDay()
        {
            Assert.True(EqMaintCycleSchedule.IsDue(Yearly, "1-1-7:15,6-1-7:15", new DateTime(2026, 1, 1, 7, 15, 0)));
            Assert.True(EqMaintCycleSchedule.IsDue(Yearly, "1-1-7:15,6-1-7:15", new DateTime(2026, 6, 1, 7, 15, 0)));
            Assert.False(EqMaintCycleSchedule.IsDue(Yearly, "1-1-7:15,6-1-7:15", new DateTime(2026, 1, 2, 7, 15, 0)));
        }

        [Theory]
        [InlineData(0, "07:15")]
        [InlineData(1000, "")]
        [InlineData(9999, "07:15")]
        public void NoneOrBlankOrUnknown_IsNotDue(int cycleType, string cycleValue)
        {
            Assert.False(EqMaintCycleSchedule.IsDue(cycleType, cycleValue, new DateTime(2026, 11, 22, 7, 15, 0)));
        }

        [Fact]
        public void NullCycleValue_IsNotDue()
        {
            Assert.False(EqMaintCycleSchedule.IsDue(Daily, null, new DateTime(2026, 11, 22, 7, 15, 0)));
        }

        [Fact]
        public void InvalidToken_DoesNotBlockAValidSibling()
        {
            Assert.True(EqMaintCycleSchedule.IsDue(Daily, "abc,07:15", new DateTime(2026, 11, 22, 7, 15, 0)));
            Assert.False(EqMaintCycleSchedule.IsDue(None, "07:15", new DateTime(2026, 11, 22, 7, 15, 0)));
        }
    }
}
