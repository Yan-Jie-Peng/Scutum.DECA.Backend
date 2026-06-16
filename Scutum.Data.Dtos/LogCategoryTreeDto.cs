using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 日志分类树节点
    /// </summary>
    public class LogCategoryDto
    {
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 分类值
        /// </summary>
        public string CategroyValue { get; set; }

        /// <summary>
        /// 子分类列表
        /// </summary>
        public List<LogCategoryDto> Children { get; set; } = new List<LogCategoryDto>();
    }
}
