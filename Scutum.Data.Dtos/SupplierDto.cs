using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 供应商
/// </summary>
public partial class SupplierDto
{
    /// <summary>
    /// 供应商 ID
    /// </summary>
    public int SupplierId { get; set; }

    /// <summary>
    /// 供应商编码
    /// </summary>
    public string SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string SupplierName { get; set; }

    /// <summary>
    /// 供应商简称
    /// </summary>
    public string SupplierShortName { get; set; }

    /// <summary>
    /// 供应商类型
    /// </summary>
    public int SupplierType { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
