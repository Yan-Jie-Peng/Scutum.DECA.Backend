using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.QueryBuilder.Native.Services;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using DevExpress.XtraReports.Web.ReportDesigner;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Api.Extensions;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// Reporting接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Reporting")]
    public class ReportingController : ControllerBase
    {
        private readonly IReportingService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public ReportingController(IReportingService service)
        {
            _Service = service;
        }

        #region 数据源

        /// <summary>
        /// DataSource
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetDataSourceList()
        {
            var result = _Service.GetDataSourceList();
            return ExecResult.Success(result);
        }

        #endregion

        #region 打印模板

        /// <summary>
        /// 创建PrintTemplate
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult CreatePrintTemplate(PrintTemplateDto entity)
        {
            _Service.CreatePrintTemplate(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑PrintTemplate
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UpdatePrintTemplate(PrintTemplateDto entity)
        {
            _Service.UpdatePrintTemplate(entity);
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除PrintTemplate
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult DeletePrintTemplate(int id)
        {
            _Service.DeletePrintTemplate(id);
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询PrintTemplate
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetPrintTemplateById(int id)
        {
            var result = _Service.GetPrintTemplateById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询PrintTemplate列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult GetPrintTemplateList(QueryCondition queryCondition)
        {
            var result = _Service.GetPrintTemplateList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion

        [HttpPost]
        [AllowAnonymous]
        public ActionResult GetReportDesignerModel(string reportUrl)
        {
            try
            {
                string modelJsonScript =
                    new ReportDesignerClientSideModelGenerator(HttpContext.RequestServices)
                    .GetJsonModelScript(reportUrl, null, "DXXRD", "DXXRDV", "DXXQB");
                return Content(modelJsonScript, "application/json");
            }
            catch (Exception ex)
            {
                return Content(ex.Message, "application/json");
            }
        }

        [HttpGet]
        public ActionResult Version()
        {
            var asm = typeof(CustomReportStorageWebExtension).Assembly;
            var infoVer = asm
                .GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false)
                .OfType<System.Reflection.AssemblyInformationalVersionAttribute>()
                .FirstOrDefault();

            var loc = "";
            try { loc = asm.Location; } catch { loc = "(no location)"; }

            var fileVer = "";
            try { fileVer = FileVersionInfo.GetVersionInfo(loc).FileVersion ?? ""; } catch { }

            return Content(
                $"asm={asm.FullName}\ninfoVersion={infoVer?.InformationalVersion ?? ""}\nfileVersion={fileVer}\nlocation={loc}\npid={Environment.ProcessId}\n",
                "text/plain; charset=utf-8"
            );
        }

        [HttpGet]
        public ActionResult LastError()
        {
            var s = ReportDesignerDiagnostics.GetLastError();
            if (string.IsNullOrWhiteSpace(s))
            {
                return Content($"NO_ERROR_RECORDED\npid={Environment.ProcessId}\n", "text/plain; charset=utf-8");
            }
            return Content($"{s}\npid={Environment.ProcessId}\n", "text/plain; charset=utf-8");
        }
    }
    [AllowAnonymous]
    [Route("DXXRDV")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class CustomWebDocumentViewerController : WebDocumentViewerController
    {
        public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService controllerService) : base(controllerService)
        {
        }
        public override async Task<IActionResult> Invoke()
        {
            try
            {
                return await base.Invoke();
            }
            catch (Exception ex)
            {
                ReportDesignerDiagnostics.RememberError(ex, "DXXQB Invoke");
                throw;
            }
        }
    }
    [AllowAnonymous]
    [Route("DXXRD")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class CustomReportDesignerController : ReportDesignerController
    {
        public CustomReportDesignerController(IReportDesignerMvcControllerService controllerService) : base(controllerService)
        {
        }
        public override async Task<IActionResult> Invoke()
        {
            try
            {
                return await base.Invoke();
            }
            catch (Exception ex)
            {
                ReportDesignerDiagnostics.RememberError(ex, "DXXQB Invoke");
                throw;
            }
        }
    }
    [AllowAnonymous]
    [Route("DXXQB")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class CustomQueryBuilderController : QueryBuilderController
    {
        public CustomQueryBuilderController(IQueryBuilderMvcControllerService controllerService) : base(controllerService)
        {
        }
        public override async Task<IActionResult> Invoke()
        {
            try
            {
                return await base.Invoke();
            }
            catch (Exception ex)
            {
                ReportDesignerDiagnostics.RememberError(ex, "DXXQB Invoke");
                throw;
            }
        }
    }
}
