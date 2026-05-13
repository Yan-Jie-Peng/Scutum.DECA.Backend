using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SubtitleDto
{
    public int SubtitleId { get; set; }

    public int SubtitleTypeId { get; set; }

    public string SubtitleTypeName { get; set; }

    public int Frequency { get; set; }


    public string ForeColor { get; set; }


    public string BackColor { get; set; }

    public bool IsShowAlways { get; set; }


    public int SubtitleSN { get; set; }


    public string SubtitleContext { get; set; }


    public bool IsEnable { get; set; }
}
