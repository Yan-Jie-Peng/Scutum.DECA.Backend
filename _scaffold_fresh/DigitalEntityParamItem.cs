using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DigitalEntityParamItem
{
    public int DigitalEntityParamItemId { get; set; }

    public int DigitalEntityId { get; set; }

    public int ParamId { get; set; }

    public int TagId { get; set; }

    public virtual DigitalEntity DigitalEntity { get; set; }

    public virtual Param Param { get; set; }

    public virtual Tag Tag { get; set; }
}
