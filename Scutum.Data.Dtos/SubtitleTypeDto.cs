using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SubtitleTypeDto
{
    public int SubtitleTypeId { get; set; }

    public string SubtitleTypeName { get; set; }


    public int Frequency { get; set; }


    public string ForeColor { get; set; }


    public string BackColor { get; set; }

    public bool IsShowAlways { get; set; }

    public virtual ICollection<SubtitleDto> Subtitle { get; set; } = new List<SubtitleDto>();
}
