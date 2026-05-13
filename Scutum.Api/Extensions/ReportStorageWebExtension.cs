using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.ReportDesigner.Native;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Scutum.Core;
using Scutum.IService;
using Scutum.Service;

namespace Scutum.Api.Extensions
{
    public class CustomReportStorageWebExtension : DevExpress.XtraReports.Web.Extensions.ReportStorageWebExtension
    {
        private readonly IReportingService _reportingService;//访问业务代码
        public static string? GetLastError() => ReportDesignerDiagnostics.GetLastError();
        private static void RememberError(Exception ex, string? url = null) =>
            ReportDesignerDiagnostics.RememberError(ex, $"ReportStorage url='{url ?? "null"}'");
        private static byte[] EmptyReportBytes()
        {
            var empty = new XtraReport { DataSource = null };
            using var ms = new MemoryStream();
            empty.SaveLayoutToXml(ms);
            return ms.ToArray();
        }
        private readonly string _reportDirectory = "";
        private const string FileExtension = ".repx";
        private readonly Dictionary<string, Func<XtraReport>> _predefinedReports = new Dictionary<string, Func<XtraReport>> { };
        protected IWebHostEnvironment Environment { get; }
        protected IHttpContextAccessor HttpContextAccessor { get; }
        public CustomReportStorageWebExtension(IReportingService reportingService, string reportDirectory = "")
        {
            _reportingService = reportingService;
            _reportDirectory = reportDirectory;
        }

        public override bool CanSetData(string url)
        {
            return true;
        }

        public override bool IsValidUrl(string url)
        {
            return true;
        }

        public override byte[] GetData(string url)
        {
            try
            {
                // Web 设计器在“新建报表/初始加载”阶段可能会传入非数字的 reportUrl（如空串、new、临时标识等）。
                // 这里绝不抛异常，避免 /DXXRD 500。
                if (!int.TryParse(url, out var id))
                {
                    return EmptyReportBytes();
                }
                var template = _reportingService.GetPrintTemplateById(id);
                if (template == null || string.IsNullOrWhiteSpace(template.DataSourceName))
                {
                    return EmptyReportBytes();
                }

                // 使用已加载程序集解析类型，避免 Assembly.Load("VolPro.Core") 在部分宿主环境下失败
                var entityAssembly = Assembly.Load("Scutum.Data.Dtos");
                var sourceTypeName = $"Scutum.Data.Dtos.{template.DataSourceName}";
                var sourceType = entityAssembly.GetType(sourceTypeName, throwOnError: false, ignoreCase: false);

                if (sourceType == null)
                {
                    ReportDesignerDiagnostics.RememberInfo(
                        $"GetType failed: '{sourceTypeName}' in {entityAssembly.FullName}",
                        $"ReportStorage url='{url}'");
                    return EmptyReportBytes();
                }

                XtraReport report;
                if (template.TemplateFile == null || template.TemplateFile.Length == 0)
                {
                    report = new XtraReport();
                }
                else
                {
                    using var stream = new MemoryStream(template.TemplateFile);
                    try { report = XtraReport.FromStream(stream); }
                    catch { report = null; }

                    if (report == null)
                    {
                        report = new XtraReport();
                        // 模板损坏时不阻塞设计器；修复失败也仅记录错误
                        try
                        {
                            using var fixStream = new MemoryStream();
                            report.SaveLayoutToXml(fixStream);
                            _reportingService.UpdateReportTemplateFile(id, fixStream.ToArray());
                        }
                        catch (Exception ex)
                        {
                            RememberError(ex, url);
                        }
                    }
                }

                AttachDesignTimeObjectDataSource(report, sourceType);
                using var msStream = new MemoryStream();
                report.SaveLayoutToXml(msStream);
                return msStream.ToArray();
            }
            catch (Exception ex)
            {
                RememberError(ex, url);
                return EmptyReportBytes();
            }
        }

        /// <summary>
        /// 直接设置 IList 再 SaveLayoutToXml 时，数据源通常不会写入 REPX，Web 设计器二次加载后字段列表会丢。
        /// 使用 <see cref="ObjectDataSource"/> 可把架构持久化进布局，Field List / 表达式编辑器才能稳定看到字段。
        /// </summary>
        private static void AttachDesignTimeObjectDataSource(XtraReport report, Type rowType)
        {
            var listData = CreateDesignTimeObjectDataSource(rowType);
            var ods = new ObjectDataSource { Name = rowType.Name };
            ods.BeginUpdate();
            ods.DataSource = listData;
            ods.EndUpdate();
            try
            {
                ods.RebuildResultSchema();
            }
            catch (Exception ex)
            {
                ReportDesignerDiagnostics.RememberInfo(ex.ToString(), "ObjectDataSource.RebuildResultSchema");
                report.DataSource = listData;
                return;
            }

            report.DataSource = ods;
        }

        private static object CreateDesignTimeObjectDataSource(Type dtoType)
        {
            // Web 设计器在加载字段列表/渲染时会尝试“加载数据”。
            // 如果仅设置 DataSourceType=DTO 且没有 DataMember（取数方法），设计器可能会尝试 Fill 并抛异常。
            // 这里给一个 List<DTO> 的样例实例，保证设计时能稳定枚举字段。
            var list = CreateListWithOneItem(dtoType);
            return list ?? (IList)Array.CreateInstance(dtoType, 0);
        }
        private static object CreateListWithOneItem(Type itemType)
        {
            try
            {
                var listType = typeof(List<>).MakeGenericType(itemType);
                var list = (IList)Activator.CreateInstance(listType);
                object item;
                try
                {
                    item = Activator.CreateInstance(itemType);
                }
                catch
                {
                    // DTO 无默认构造时，仍然返回空列表（字段列表仍可通过 Type 推断，但不会尝试实例化）
                    return list;
                }
                list.Add(item);
                return list;
            }
            catch
            {
                return null;
            }
        }

        public override Dictionary<string, string> GetUrls()
        {
            return new Dictionary<string, string>();
        }

        public override void SetData(XtraReport report, string url)
        {
            try
            {
                if (!int.TryParse(url, out var id))
                {
                    return;
                }
                using var stream = new MemoryStream();
                report.SaveLayoutToXml(stream);
                _reportingService.UpdateReportTemplateFile(id, stream.ToArray());
                //RememberError(new InvalidOperationException($"保存模板失败(ReportTemplateId={url})"));
            }
            catch (Exception ex)
            {
                RememberError(ex, url);
            }
        }

        public override string SetNewData(XtraReport report, string defaultUrl)
        {
            SetData(report, defaultUrl);
            return defaultUrl;
        }
    }
}
