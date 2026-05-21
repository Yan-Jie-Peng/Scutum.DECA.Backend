using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class WorkCenterDto
    {
        public int WorkCenterId { get; set; }

        public int AreaId { get; set; }

        public string AreaCode { get; set; }

        public string AreaName { get; set; }

        public int WorkCenterType { get; set; }

        public string WorkCenterCode { get; set; }

        public string WorkCenterName { get; set; }

        public string WorkCenterSpec { get; set; }

        public string Memo { get; set; }
    }

    /// <summary>
    /// 中心概要信息
    /// </summary>
    public partial class WorkCenterSummaryDto
    {
        public int WorkCenterId { get; set; }

        public int AreaId { get; set; }

        public int WorkCenterType { get; set; }

        public string WorkCenterCode { get; set; }

        public string WorkCenterName { get; set; }

        public int WorkCenterStatus { get; set; }

        /// <summary>
        /// 发生故障
        /// </summary>
        public bool HasFault { get; set; }

        /// <summary>
        /// 发生报警
        /// </summary>
        public bool HasAlarm { get; set; }

        /// <summary>
        /// 发生提示
        /// </summary>
        public bool HasNotification { get; set; }

        /// <summary>
        /// 周期数
        /// </summary>
        public decimal CycleCount { get; set; }

        /// <summary>
        /// 当前工单号
        /// </summary>
        public string WorkOrderNo { get; set; }

        /// <summary>
        /// 计划数量（当前工单）
        /// </summary>
        public decimal Qty { get; set; }

        /// <summary>
        /// 理论数量（当前工单）
        /// </summary>
        public decimal CalcQty {  get; set; }

        /// <summary>
        /// 实际数量（当前工单）
        /// </summary>
        public decimal CpltQty {  get; set; }

        public decimal Ct { get; set; }

        public double Oee { get; set; }

        public double YesterdayOee { get; set; }

        public string Memo { get; set; }

        public string WorkCenterImage { get; set; }

        public virtual ICollection<EqStatusConcatDto> EqStatusConcat { get; set; } = new List<EqStatusConcatDto>();
    }
}
