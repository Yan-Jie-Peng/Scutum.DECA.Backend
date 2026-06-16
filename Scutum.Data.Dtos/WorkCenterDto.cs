using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 工作中心
    /// </summary>
    public partial class WorkCenterDto
    {
        /// <summary>
        /// 工作中心Id
        /// </summary>
        public int WorkCenterId { get; set; }

        /// <summary>
        /// 区域Id
        /// </summary>
        public int AreaId { get; set; }

        /// <summary>
        /// 区域编码
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 工作中心类型
        /// </summary>
        public int WorkCenterType { get; set; }

        /// <summary>
        /// 工作中心编码
        /// </summary>
        public string WorkCenterCode { get; set; }

        /// <summary>
        /// 工作中心名称
        /// </summary>
        public string WorkCenterName { get; set; }

        /// <summary>
        /// 工作中心规格
        /// </summary>
        public string WorkCenterSpec { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }

    /// <summary>
    /// 中心概要信息
    /// </summary>
    public partial class WorkCenterSummaryDto
    {
        /// <summary>
        /// 工作中心Id
        /// </summary>
        public int WorkCenterId { get; set; }

        /// <summary>
        /// 区域Id
        /// </summary>
        public int AreaId { get; set; }

        /// <summary>
        /// 工作中心类型
        /// </summary>
        public int WorkCenterType { get; set; }

        /// <summary>
        /// 工作中心编码
        /// </summary>
        public string WorkCenterCode { get; set; }

        /// <summary>
        /// 工作中心名称
        /// </summary>
        public string WorkCenterName { get; set; }

        /// <summary>
        /// 工作中心状态
        /// </summary>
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

        /// <summary>
        /// 周期时间
        /// </summary>
        public decimal Ct { get; set; }

        /// <summary>
        /// 设备综合效率（OEE）
        /// </summary>
        public double Oee { get; set; }

        /// <summary>
        /// 昨日设备综合效率（OEE）
        /// </summary>
        public double YesterdayOee { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 工作中心图片
        /// </summary>
        public string WorkCenterImage { get; set; }

        /// <summary>
        /// 设备状态汇总列表
        /// </summary>
        public virtual ICollection<EqStatusConcatDto> EqStatusConcat { get; set; } = new List<EqStatusConcatDto>();
    }
}
