using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using DevExpress.XtraReports.UI;

namespace Scutum.Service.Reporting
{
    /// <summary>
    /// DevExpress .repx 加载与导出 PDF（对齐 HMI LabelReportHelper 的规范化逻辑）。
    /// </summary>
    internal static class LabelReportPdfHelper
    {
        private static readonly Regex LocalAssemblyReferencePath = new Regex(
            @"Reference Path=""(?<path>[^""]*[\\/])(?<name>Scutum\.Hmi\.exe|Newtonsoft\.Json\.dll)""",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex LocalAssemblyLocation = new Regex(
            @"<AssemblyLocation>(?<path>[^<]*[\\/])(?<name>Scutum\.Hmi\.exe)</AssemblyLocation>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly string[][] ObsoleteTypeNameMap =
        {
            new[] { "Scutum.Hmi.Dtos.WorkOrder", "Scutum.Hmi.Api.WorkOrderDto" },
            new[] { "Scutum.Hmi.Dtos.ManufacturingOrder", "Scutum.Hmi.Api.MfgOrderDto" },
        };

        public static byte[] ExportToPdf(byte[] repxBytes, DataTable data)
        {
            if (repxBytes == null || repxBytes.Length == 0)
                throw new ArgumentException("模板文件为空。", nameof(repxBytes));
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            using var report = new XtraReport();
            LoadLayoutSafe(report, repxBytes);
            report.DataSource = data;
            report.DataMember = string.Empty;

            using var ms = new MemoryStream();
            report.ExportToPdf(ms);
            return ms.ToArray();
        }

        public static DataTable BuildPrintTable(object rowDto, int labelCount)
        {
            if (rowDto == null)
                throw new ArgumentNullException(nameof(rowDto));
            if (labelCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(labelCount));

            var table = new DataTable("PrintData");
            var props = rowDto.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .ToList();

            foreach (var prop in props)
            {
                var colType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                if (colType.IsEnum)
                    colType = Enum.GetUnderlyingType(colType);
                if (colType == typeof(byte[]))
                    continue;
                if (colType == typeof(DateOnly))
                    colType = typeof(DateTime);
                table.Columns.Add(prop.Name, colType);
            }

            for (var i = 0; i < labelCount; i++)
            {
                var row = table.NewRow();
                foreach (var prop in props)
                {
                    if (!table.Columns.Contains(prop.Name))
                        continue;
                    var value = prop.GetValue(rowDto, null);
                    if (value is DateOnly dateOnly)
                        value = dateOnly.ToDateTime(TimeOnly.MinValue);
                    row[prop.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }

        private static void LoadLayoutSafe(XtraReport report, byte[] repxBytes)
        {
            var normalized = NormalizeRepxAssemblyReferences(repxBytes);
            using var ms = new MemoryStream(normalized);
            report.LoadLayout(ms);
        }

        private static byte[] NormalizeRepxAssemblyReferences(byte[] repxBytes)
        {
            if (repxBytes == null || repxBytes.Length == 0)
                return repxBytes;

            if (!LooksLikeTextRepx(repxBytes))
                return repxBytes;

            var text = Encoding.UTF8.GetString(repxBytes);
            var patched = text;

            foreach (var pair in ObsoleteTypeNameMap)
            {
                if (patched.IndexOf(pair[0], StringComparison.Ordinal) >= 0)
                    patched = patched.Replace(pair[0], pair[1]);
            }

            if (patched.IndexOf("Reference Path=", StringComparison.OrdinalIgnoreCase) >= 0
                || patched.IndexOf("<AssemblyLocation>", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory
                              .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                patched = LocalAssemblyReferencePath.Replace(patched, m =>
                {
                    var fullPath = Path.Combine(baseDir, m.Groups["name"].Value);
                    return "Reference Path=\"" + fullPath + "\"";
                });

                patched = LocalAssemblyLocation.Replace(patched, m =>
                {
                    var fullPath = Path.Combine(baseDir, m.Groups["name"].Value);
                    return "<AssemblyLocation>" + fullPath + "</AssemblyLocation>";
                });
            }

            if (string.Equals(patched, text, StringComparison.Ordinal))
                return repxBytes;

            return Encoding.UTF8.GetBytes(patched);
        }

        private static bool LooksLikeTextRepx(byte[] bytes)
        {
            var len = Math.Min(bytes.Length, 64);
            var head = Encoding.UTF8.GetString(bytes, 0, len).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
            return head.StartsWith("///", StringComparison.Ordinal)
                   || head.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase)
                   || head.StartsWith("<", StringComparison.Ordinal);
        }
    }
}
