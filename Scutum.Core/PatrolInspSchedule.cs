using System;

namespace Scutum.Core
{
    /// <summary>
    /// 过程巡检推送节拍。间隔按工作时间计算，每天 12:00–13:00、17:00–18:00 不计入。
    /// 到期时刻落在休息开始或休息途中时，顺延到该段休息结束。
    /// </summary>
    public static class PatrolInspSchedule
    {
        public const int IntervalHours = 2;

        private static readonly (TimeOnly Start, TimeOnly End)[] MealBreaks =
        {
            (new TimeOnly(12, 0), new TimeOnly(13, 0)),
            (new TimeOnly(17, 0), new TimeOnly(18, 0))
        };

        public static bool IsMealBreak(DateTime time)
        {
            return AlignAfterBreak(time) != time;
        }

        /// <summary>
        /// 从锚点起经过 <see cref="IntervalHours"/> 小时工作时间后的下一次推送时刻。
        /// </summary>
        public static DateTime NextDue(DateTime anchor)
        {
            var cursor = AlignAfterBreak(anchor);
            var remaining = TimeSpan.FromHours(IntervalHours);
            while (true)
            {
                var breakStart = NextBreakStart(cursor);
                var available = breakStart - cursor;
                if (remaining < available)
                    return cursor + remaining;
                if (remaining == available)
                    return AlignAfterBreak(breakStart);

                remaining -= available;
                cursor = AlignAfterBreak(breakStart);
            }
        }

        private static DateTime AlignAfterBreak(DateTime time)
        {
            var clock = TimeOnly.FromDateTime(time);
            foreach (var meal in MealBreaks)
            {
                if (clock >= meal.Start && clock < meal.End)
                    return time.Date.Add(meal.End.ToTimeSpan());
            }

            return time;
        }

        private static DateTime NextBreakStart(DateTime time)
        {
            var best = DateTime.MaxValue;
            foreach (var meal in MealBreaks)
            {
                var candidate = time.Date.Add(meal.Start.ToTimeSpan());
                if (candidate <= time)
                    candidate = candidate.AddDays(1);
                if (candidate < best)
                    best = candidate;
            }

            return best;
        }
    }
}
