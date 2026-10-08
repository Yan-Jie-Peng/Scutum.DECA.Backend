using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Scutum.Core
{
    /// <summary>
    /// IndicatorExpr 白名单公式引擎：支持 FactProd/FactEq/FactLabor/FactQuality 数值列与四则运算。
    /// </summary>
    public static class IndicatorExprEngine
    {
        private static readonly HashSet<string> AllowedFields = new(StringComparer.OrdinalIgnoreCase)
        {
            "FactProd.PlanQty", "FactProd.StdQty", "FactProd.OutputQty", "FactProd.ReworkQty",
            "FactProd.ScrapQty", "FactProd.QualifiedQty", "FactProd.UnqualifiedQty",
            "FactProd.PlanHours", "FactProd.RunHours", "FactProd.StdWorkHours",
            "FactProd.ClosedOrderCount", "FactProd.OrderCount",
            "FactProd.PlanWindowHours", "FactProd.OnTimeRunHours",
            "FactEq.ProductiveHours", "FactEq.StandbyHours", "FactEq.UnscheduledDowntimeHours",
            "FactEq.EngineeringHours", "FactEq.ScheduledDowntimeHours", "FactEq.NonScheduledTimeHours",
            "FactEq.TotalHours", "FactEq.FailureCount", "FactEq.RepairCount",
            "FactLabor.PlanHeadCount", "FactLabor.ActualHeadCount",
            "FactLabor.PlanManHours", "FactLabor.ActualManHours", "FactLabor.OvertimeHours",
            "FactQuality.FaiTotalCount", "FactQuality.FaiQualifiedCount",
            "FactQuality.ProcessTotalCount", "FactQuality.ProcessQualifiedCount",
            "FactQuality.FinalTotalQty", "FactQuality.FinalQualifiedQty", "FactQuality.FinalDefectQty"
        };

        private static readonly Regex TokenRegex = new(
            @"Fact(?:Prod|Eq|Labor|Quality)\.[A-Za-z][A-Za-z0-9]*|\d+(\.\d+)?|[+\-*/()]",
            RegexOptions.Compiled);

        public static IReadOnlyCollection<string> GetAllowedFields() => AllowedFields.ToList();

        public static void Validate(string expr)
        {
            if (string.IsNullOrWhiteSpace(expr))
                throw new ArgumentException("指标表达式不能为空。");

            var normalized = expr.Replace(" ", "");
            var matches = TokenRegex.Matches(normalized);
            if (matches.Count == 0 || string.Concat(matches.Cast<Match>().Select(m => m.Value)) != normalized)
                throw new ArgumentException("指标表达式含非法字符或格式不正确。");

            foreach (Match match in matches)
            {
                var token = match.Value;
                if (token.Length == 1 && "+-*/()".Contains(token))
                    continue;
                if (decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                    continue;
                if (!AllowedFields.Contains(token))
                    throw new ArgumentException($"指标表达式含未授权字段：{token}");
            }

            // 用占位 1 试算，确认括号/语法合法
            Evaluate(expr, AllowedFields.ToDictionary(f => f, _ => 1m));
        }

        public static HashSet<string> ExtractFields(string expr)
        {
            Validate(expr);
            var fields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match match in TokenRegex.Matches(expr.Replace(" ", "")))
            {
                if (AllowedFields.Contains(match.Value))
                    fields.Add(CanonicalField(match.Value));
            }
            return fields;
        }

        public static decimal Evaluate(string expr, IDictionary<string, decimal> values)
        {
            if (string.IsNullOrWhiteSpace(expr))
                return 0m;

            var normalized = expr.Replace(" ", "");
            var replaced = TokenRegex.Replace(normalized, match =>
            {
                var token = match.Value;
                if (token.Length == 1 && "+-*/()".Contains(token))
                    return token;
                if (decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                    return token;

                var key = CanonicalField(token);
                if (!values.TryGetValue(key, out var v) && !values.TryGetValue(token, out v))
                    v = 0m;
                return v.ToString(CultureInfo.InvariantCulture);
            });

            try
            {
                var result = new DataTable().Compute(replaced, null);
                if (result == null || result == DBNull.Value)
                    return 0m;
                var d = Convert.ToDouble(result, CultureInfo.InvariantCulture);
                if (double.IsNaN(d) || double.IsInfinity(d))
                    return 0m;
                return Convert.ToDecimal(d, CultureInfo.InvariantCulture);
            }
            catch (DivideByZeroException)
            {
                return 0m;
            }
            catch (EvaluateException)
            {
                return 0m;
            }
        }

        private static string CanonicalField(string field)
        {
            return AllowedFields.First(a => a.Equals(field, StringComparison.OrdinalIgnoreCase));
        }
    }
}
