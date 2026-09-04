using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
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
        public ExecResult<Dictionary<string, string>> GetDataSourceList()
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
        public ExecResult<PrintTemplateDto> GetPrintTemplateById(int id)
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
        public ExecResult<QueryResult<PrintTemplateDto>> GetPrintTemplateList(QueryCondition queryCondition)
        {
            var result = _Service.GetPrintTemplateList(queryCondition);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 上传/覆盖打印模板 .repx 文件
        /// </summary>
        [HttpPost]
        public ExecResult UpdateReportTemplateFile(int id, [FromBody] byte[] templateFile)
        {
            _Service.UpdateReportTemplateFile(id, templateFile ?? Array.Empty<byte>());
            return ExecResult.Success();
        }

        /// <summary>
        /// 按模板与单据渲染标签 PDF（Base64）
        /// </summary>
        [HttpPost]
        public ExecResult<string> RenderLabel(RenderLabelRequest request)
        {
            var pdf = _Service.RenderLabel(request);
            return ExecResult.Success(Convert.ToBase64String(pdf ?? Array.Empty<byte>()));
        }

        #endregion

        #region 打印历史

        /// <summary>
        /// 记录一次打印
        /// </summary>
        [HttpPost]
        public ExecResult<int> CreatePrintHistory(PrintHistoryDto entity)
        {
            var id = _Service.CreatePrintHistory(entity);
            return ExecResult.Success(id);
        }

        /// <summary>
        /// 按 Id 查询打印历史
        /// </summary>
        [HttpGet]
        public ExecResult<PrintHistoryDto> GetPrintHistoryById(int id)
        {
            var result = _Service.GetPrintHistoryById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 按单据查询打印历史
        /// </summary>
        [HttpGet]
        public ExecResult<List<PrintHistoryDto>> GetPrintHistoryByOrder(int orderType, int orderId)
        {
            var result = _Service.GetPrintHistoryByOrder(orderType, orderId);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询打印历史列表
        /// </summary>
        [HttpPost]
        public ExecResult<QueryResult<PrintHistoryDto>> GetPrintHistoryList(QueryCondition queryCondition)
        {
            var result = _Service.GetPrintHistoryList(queryCondition);
            return ExecResult.Success(result);
        }

        #endregion
    }
}
