using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 标签及报告服务类
    /// </summary>
    public interface IReportingService
    {
        #region 数据源

        /// <summary>
        /// 获取数据源列表
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetDataSourceList();

        #endregion

        #region 打印模板

        void CreatePrintTemplate(PrintTemplateDto entity);

        void UpdatePrintTemplate(PrintTemplateDto entity);

        void DeletePrintTemplate(int id);

        void UpdateReportTemplateFile(int id, byte[] templateFile);

        PrintTemplateDto GetPrintTemplateById(int id);

        QueryResult<PrintTemplateDto> GetPrintTemplateList(QueryCondition queryCondition);

        /// <summary>
        /// 按模板与单据渲染标签 PDF（返回 PDF 字节）
        /// </summary>
        byte[] RenderLabel(RenderLabelRequest request);

        #endregion

        #region 打印历史

        /// <summary>
        /// 记录一次打印（打印成功后由前端调用，打印人从 JWT 自动获取）
        /// </summary>
        int CreatePrintHistory(PrintHistoryDto entity);

        /// <summary>
        /// 按 Id 查询单条打印历史
        /// </summary>
        PrintHistoryDto GetPrintHistoryById(int id);

        /// <summary>
        /// 按单据查询打印历史
        /// </summary>
        List<PrintHistoryDto> GetPrintHistoryByOrder(int orderType, int orderId);

        /// <summary>
        /// 分页/条件查询打印历史
        /// </summary>
        QueryResult<PrintHistoryDto> GetPrintHistoryList(QueryCondition queryCondition);

        #endregion

    }
}
