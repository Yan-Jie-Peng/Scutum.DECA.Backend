using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;
/// <summary>
/// 工步指定SIP
/// </summary>
public partial class RoutingCheckpointAsgmtDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 工步ID
    /// </summary>
    public int StepId { get; set; }

    /// <summary>
    /// SIPID
    /// </summary>
    public int SipId { get; set; }

    /// <summary>
    /// SIP名称
    /// </summary>
    public string SipName { get; set; }

    /// <summary>
    /// SIP类型
    /// </summary>
    public int SipType { get; set; }
}
