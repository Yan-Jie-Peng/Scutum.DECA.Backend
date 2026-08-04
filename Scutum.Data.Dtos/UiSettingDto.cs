using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class UiSettingDto
    {
        public int UiSettingId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string SystemClient { get; set; }
        public bool IsPublic { get; set; }
        public List<UiTableDto> UiTables { get; set; } = new List<UiTableDto>();
    }
    public class UiTableDto
    {
        public int UiTableId { get; set; }
        public string UiTableCode { get; set; }
        public List<UiColumnDto> UiColumns { get; set; } = new List<UiColumnDto>();
    }
    public class UiColumnDto
    {
        public int UiColumnId { get; set; }
        public string ColumnCode { get; set; }
        public int ColumnSn { get; set; }
        public int ColumnWidth { get; set; }
        public string ColumnDisplayName { get; set; }
        public string FormatString { get; set; }
        public int AlignMode { get; set; }
        public bool IsVisible { get; set; }
        public int FreezeMode { get; set; }
    }
}
