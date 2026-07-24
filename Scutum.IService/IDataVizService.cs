using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 负责数据可视化呈现
    /// 应用终端Client：手机Mob/平板Tab/电视机Tv/电脑Pc
    /// 服务对象：物理实体与业务对象；绩效由IPerfAnalysisService提供
    /// </summary>
    public interface IDataVizService
    {
        /// <summary>
        /// 查看 Area 下 WorkCenter 当下概要（基本信息、在制工单、主设备当日运行时长、当日 KPI）
        /// </summary>
        /// <param name="areaId">区域 Id</param>
        List<WorkCenterOverviewDto> GetAreaWorkCenterOverview(string areaIds);

        /// <summary>
        /// 查看 Area 下 WorkOrder 概要（基本信息、关联 MfgOrder、工时/产量/产能）
        /// </summary>
        QueryResult<WorkOrderOverviewDto> GetAreaWorkOrderOverview(string areaIds, QueryCondition queryCondition);
    }
}
