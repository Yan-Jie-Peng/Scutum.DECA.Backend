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
}
