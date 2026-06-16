using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 计量单位组
    /// </summary>
    public partial class UnitGroupDto
    {
    /// <summary>
    /// 默认构造函数，初始化关联集合
    /// </summary>
    public UnitGroupDto()
        {
            Inventory = new List<InventoryDto>();
            Unit = new List<UnitDto>();
        }

        /// <summary>
        /// 单位组Id
        /// </summary>
        public int UnitGroupId { get; set; }

        /// <summary>
        /// 单位组编码
        /// </summary>
        public string UnitGroupCode { get; set; }

        /// <summary>
        /// 单位组名称
        /// </summary>
        public string UnitGroupName { get; set; }

        /// <summary>
        /// 是否固定换算率
        /// </summary>
        public bool IsFixedExchangeRate { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 关联存货列表
        /// </summary>
        public virtual IList<InventoryDto> Inventory { get; set; }

        /// <summary>
        /// 单位列表
        /// </summary>
        public virtual IList<UnitDto> Unit { get; set; }
    }
}
