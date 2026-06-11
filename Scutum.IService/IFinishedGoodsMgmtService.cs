using System;
using System.Collections.Generic;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 成品管理服务：区域时间段成品产出查询，及按制造订单钻取物料使用与工单清单（只读）。
    /// 成品完工单维护见 IOrderMgmtService；物料流水维护见 IRawMaterialMgmtService。
    /// </summary>
    public interface IFinishedGoodsMgmtService
    {
        #region 成品产出

        /// <summary>
        /// 按区域与时间段查询成品产出明细（基于 ProdCpltOrder，默认仅已审核，按 ProdCpltOrderDate 过滤）。
        /// </summary>
        /// <param name="areaId">区域</param>
        /// <param name="beginDateTime">开始时间（含）</param>
        /// <param name="endDateTime">结束时间（含）</param>
        /// <param name="productId">可选，按成品物料过滤</param>
        List<FinishedGoodsOutputDto> GetFinishedGoodsOutputList(
            int areaId,
            DateTime beginDateTime,
            DateTime endDateTime,
            int? productId = null);

        #endregion

        #region MO 钻取

        /// <summary>
        /// 按制造订单查询物料使用明细（叫料/收料/耗料/退料全流水，按时间倒序）。
        /// </summary>
        MfgOrderMaterialUsageDto GetMfgOrderMaterialUsage(int mfgOrderId);

        /// <summary>
        /// 按制造订单查询关联工单清单。
        /// </summary>
        List<FinishedGoodsWorkOrderDto> GetWorkOrderListByMfgOrderId(int mfgOrderId);

        #endregion
    }
}
