using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DigitalEntityParamTmpl
{
    public int DigitalEntityParamTmplId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public int DigitalEntityParamTypeId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public int DigitalEntityParamGroupId { get; set; }

    public int DigitalEntityParamAttrId { get; set; }

    public int ParamId { get; set; }

    public bool IsKey { get; set; }

    public virtual DigitalEntityParamAttr DigitalEntityParamAttr { get; set; }

    public virtual DigitalEntityParamClass DigitalEntityParamClass { get; set; }

    public virtual DigitalEntityParamGroup DigitalEntityParamGroup { get; set; }

    public virtual DigitalEntityParamType DigitalEntityParamType { get; set; }

    public virtual DigitalEntityType DigitalEntityType { get; set; }

    public virtual Param Param { get; set; }
}
