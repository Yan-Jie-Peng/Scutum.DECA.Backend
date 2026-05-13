using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料需求
    /// </summary>
    public partial class MaterialReqDto
    {
        public int MaterialReqId { get; set; }

        public int WorkCenterId { get; set; }

        public string WorkCenterCode { get; set; }

        public string WorkCenterName { get; set; }

        public int MfgOrderId { get; set; }

        public string MfgOrderNo { get; set; }

        public virtual ICollection<MaterialReqDetailDto> MaterialReqDetail { get; set; } = new List<MaterialReqDetailDto>();
    }
}
