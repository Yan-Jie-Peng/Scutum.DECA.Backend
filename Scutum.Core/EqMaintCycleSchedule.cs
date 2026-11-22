using System;

namespace Scutum.Core
{
    /// <summary>
    /// 设备点检/保养规程的周期时间点。CycleValue 用逗号分隔同一周期内的多个时刻，当前分钟命中任一时刻即为到期。
    /// 日：HH:mm。周：星期-HH:mm（1=周一 … 7=周日）。月：日-HH:mm。
    /// 季：上|中|下-日-HH:mm（该季度第 1/2/3 个月）。年：月-日-HH:mm。
    /// </summary>
    public static class EqMaintCycleSchedule
    {
        public static bool IsDue(int cycleType, string cycleValue, DateTime now)
        {
            if (cycleType == (int)EqMaintCycleType.None || string.IsNullOrWhiteSpace(cycleValue))
                return false;

            var tokens = cycleValue.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var raw in tokens)
            {
                if (TokenMatches(cycleType, raw.Trim(), now))
                    return true;
            }

            return false;
        }

        private static bool TokenMatches(int cycleType, string token, DateTime now)
        {
            if (token.Length == 0)
                return false;

            var parts = token.Split('-');
            switch (cycleType)
            {
                case (int)EqMaintCycleType.Daily:
                    return parts.Length == 1 && TimeEquals(parts[0], now);
                case (int)EqMaintCycleType.Weekly:
                    return parts.Length == 2
                        && int.TryParse(parts[0], out var weekday)
                        && weekday == ToWeekday(now)
                        && TimeEquals(parts[1], now);
                case (int)EqMaintCycleType.Monthly:
                    return parts.Length == 2
                        && int.TryParse(parts[0], out var day)
                        && day == now.Day
                        && TimeEquals(parts[1], now);
                case (int)EqMaintCycleType.Quarterly:
                    return parts.Length == 3
                        && parts[0].Trim() == QuarterPhase(now)
                        && int.TryParse(parts[1], out var quarterDay)
                        && quarterDay == now.Day
                        && TimeEquals(parts[2], now);
                case (int)EqMaintCycleType.Yearly:
                    return parts.Length == 3
                        && int.TryParse(parts[0], out var month)
                        && month == now.Month
                        && int.TryParse(parts[1], out var yearDay)
                        && yearDay == now.Day
                        && TimeEquals(parts[2], now);
                default:
                    return false;
            }
        }

        private static int ToWeekday(DateTime now)
        {
            return now.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)now.DayOfWeek;
        }

        private static string QuarterPhase(DateTime now)
        {
            switch ((now.Month - 1) % 3)
            {
                case 0:
                    return "上";
                case 1:
                    return "中";
                default:
                    return "下";
            }
        }

        private static bool TimeEquals(string text, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            var parts = text.Trim().Split(':');
            if (parts.Length != 2)
                return false;
            if (!int.TryParse(parts[0], out var hour) || !int.TryParse(parts[1], out var minute))
                return false;
            if (hour < 0 || hour > 23 || minute < 0 || minute > 59)
                return false;

            return now.Hour == hour && now.Minute == minute;
        }
    }
}
