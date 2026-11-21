using System;
using Scutum.Core;
using Xunit;

namespace Scutum.Core.Tests
{
    public class PatrolInspScheduleTests
    {
        [Theory]
        [InlineData(8, 0, 10, 0)]
        [InlineData(10, 0, 13, 0)]
        [InlineData(11, 0, 14, 0)]
        [InlineData(13, 0, 15, 0)]
        [InlineData(15, 0, 18, 0)]
        [InlineData(16, 0, 19, 0)]
        [InlineData(16, 30, 19, 30)]
        [InlineData(18, 0, 20, 0)]
        [InlineData(12, 0, 15, 0)]
        [InlineData(12, 30, 15, 0)]
        [InlineData(17, 0, 20, 0)]
        [InlineData(17, 20, 20, 0)]
        public void NextDue_SkipsMealBreaks(int hour, int minute, int dueHour, int dueMinute)
        {
            var anchor = new DateTime(2026, 11, 21, hour, minute, 0);
            var due = PatrolInspSchedule.NextDue(anchor);

            Assert.Equal(new DateTime(2026, 11, 21, dueHour, dueMinute, 0), due);
        }

        [Fact]
        public void NextDue_CrossesMidnightWithoutMeal()
        {
            var due = PatrolInspSchedule.NextDue(new DateTime(2026, 11, 21, 23, 0, 0));

            Assert.Equal(new DateTime(2026, 11, 22, 1, 0, 0), due);
        }

        [Fact]
        public void NextDue_KeepsSecondsWhenBreakDoesNotAbsorbThem()
        {
            var due = PatrolInspSchedule.NextDue(new DateTime(2026, 11, 21, 10, 0, 37));

            Assert.Equal(new DateTime(2026, 11, 21, 13, 0, 37), due);
        }

        [Theory]
        [InlineData(12, 0, true)]
        [InlineData(12, 59, true)]
        [InlineData(13, 0, false)]
        [InlineData(17, 0, true)]
        [InlineData(17, 59, true)]
        [InlineData(18, 0, false)]
        [InlineData(10, 15, false)]
        public void IsMealBreak_UsesHalfOpenWindow(int hour, int minute, bool expected)
        {
            var time = new DateTime(2026, 11, 21, hour, minute, 0);

            Assert.Equal(expected, PatrolInspSchedule.IsMealBreak(time));
        }
    }
}
