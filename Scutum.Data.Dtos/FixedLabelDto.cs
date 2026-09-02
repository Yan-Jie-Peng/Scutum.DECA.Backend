using System;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 固定标签打印数据源（不关联订单/工单）。
    /// </summary>
    public class FixedLabelDto
    {
        /// <summary>
        /// 当前登录用户姓名（打印参数，供标签模板绑定）。
        /// </summary>
        public string CurrentUserName { get; set; }

        /// <summary>
        /// 打印日期。
        /// </summary>
        public DateTime PrintDate { get; set; }
    }
}
