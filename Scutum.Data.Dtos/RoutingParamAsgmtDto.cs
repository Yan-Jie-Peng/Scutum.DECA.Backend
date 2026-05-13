using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;
/// <summary>
/// 工序与参数的关联表
/// </summary>
public partial class RoutingParamAsgmtDto
{
    /// <summary>
    /// 工序与参数的关联表主键ID
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 参数主键ID
    /// </summary>
    public int ParamId { get; set; }
    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParamName { get; set; }
    /// <summary>
    /// 参数设定值
    /// </summary>
    public string ParamValue { get; set; }
    /// <summary>
    /// 工序ID
    /// </summary>
    public int OperationId { get; set; }
}
