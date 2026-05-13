using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class FrameDto
{
    public int FrameId { get; set; }

    public string FrameName { get; set; }

    public string FrameAddress { get; set; }

    public int FrameType { get; set; }

    public bool IsRunning { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }

    public string Content { get; set; }
}
