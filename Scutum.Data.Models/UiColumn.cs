using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class UiColumn
{
    public int UiColumnId { get; set; }

    public int UiTableId { get; set; }

    public int ColumnSn { get; set; }

    public string ColumnCode { get; set; }

    public int ColumnWidth { get; set; }

    public string ColumnDisplayName { get; set; }

    public string FormatString { get; set; }

    /// <summary>
    /// 1，Left、2，Center、3，Right，默认Right
    /// </summary>
    public int AlignMode { get; set; }

    /// <summary>
    /// 默认True
    /// </summary>
    public bool IsVisible { get; set; }

    /// <summary>
    /// 0，None，1，Left、2，Right，默认None
    /// </summary>
    public int FreezeMode { get; set; }

    public virtual UiTable UiTable { get; set; }
}
