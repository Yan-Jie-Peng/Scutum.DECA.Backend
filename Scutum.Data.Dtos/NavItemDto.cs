using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 导航项
/// </summary>
public partial class NavItemDto
{
    /// <summary>
    /// 导航项主键 ID
    /// </summary>
    public int NavItemId { get; set; }

    /// <summary>
    /// 系统客户端标识
    /// </summary>
    public string SystemClient { get; set; }

    /// <summary>
    /// 系统模块 ID
    /// </summary>
    public int SystemModuleId { get; set; }

    /// <summary>
    /// 系统功能 ID
    /// </summary>
    public int? SystemFunctionId { get; set; }

    /// <summary>
    /// 系统版本/版次
    /// </summary>
    public int SystemEdition { get; set; }

    /// <summary>
    /// 导航项类型
    /// </summary>
    public int NavItemType { get; set; }

    /// <summary>
    /// 导航项名称
    /// </summary>
    public string NavItemName { get; set; }

    /// <summary>
    /// 导航项序号
    /// </summary>
    public int NavItemSN { get; set; }

    /// <summary>
    /// 导航项图标
    /// </summary>
    public string NavItemIcon { get; set; }

    /// <summary>
    /// 导航项地址/路由
    /// </summary>
    public string NavItemAddress { get; set; }

    /// <summary>
    /// 导航项参数
    /// </summary>
    public string NavItemParams { get; set; }

    /// <summary>
    /// 是否可见
    /// </summary>
    public bool IsVisible { get; set; }

    /// <summary>
    /// 父级导航项 ID
    /// </summary>
    public int ParentId { get; set; }
}
