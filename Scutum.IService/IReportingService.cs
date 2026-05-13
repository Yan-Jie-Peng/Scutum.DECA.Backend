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

        #endregion
    }
}
