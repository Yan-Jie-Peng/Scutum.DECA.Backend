using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ToolingDto
{
    public int ToolingId { get; set; }

    public int ToolingTypeId { get; set; }

    public string ToolingTypeName { get; set; }

    public string ToolingCode { get; set; }

    public string ToolingName { get; set; }

    public string Manufacturer { get; set; }

    public DateOnly? MfgDate { get; set; }

    public string Memo { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public int StandardWorkTimes { get; set; }

    public int CurrentWorkTimes { get; set; }

    public int CavityQty { get; set; }

    public int UsefulCavityQty { get; set; }
}
