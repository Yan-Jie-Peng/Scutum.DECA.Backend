using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Frame
{
    public int FrameId { get; set; }

    public string FrameName { get; set; }

    public string FrameAddress { get; set; }

    /// <summary>
    /// Common/Popup
    /// </summary>
    public int FrameType { get; set; }

    public bool IsRunning { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }
}
