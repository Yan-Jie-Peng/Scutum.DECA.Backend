using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class LogCategoryDto
    {
        public string CategoryName { get; set; }

        public string CategroyValue { get; set; }

        public List<LogCategoryDto> Children { get; set; } = new List<LogCategoryDto>();
    }
}
