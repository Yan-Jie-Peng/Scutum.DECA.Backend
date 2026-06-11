using System.Collections.Generic;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 在制品管理服务：线边追溯（按 MO）与工序在制品只读查询。
    /// 现场物料仓 OnsiteStock 由 IRawMaterialMgmtService 管理，不参与本服务。
    /// </summary>
    public interface IWorkInProgressMgmtService
    {
        #region 线边追溯

        /// <summary>
        /// 按制造订单线边物料追溯。
        /// </summary>
        LineSideTraceResultDto GetLineSideTraceByMfgOrderId(int mfgOrderId);

        #endregion

        #region 工序在制品

        /// <summary>
        /// 按区域查询工序在制品明细（仅返回在制品数量大于 0 的执行中工单）。
        /// 工序在制品 = 计划量 − 累计良品报工。
        /// </summary>
        List<ProductionWipDetailDto> GetProductionWipList(int areaId);

        #endregion
    }
}
