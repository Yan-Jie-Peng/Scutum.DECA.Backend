using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.Alarming;

/// <summary>
/// 报警模块全局配置（连接串、DbContext 等由宿主在启动时注入，用法对齐 <see cref="Scutum.IIoT.DataAcqArgs"/>）。
/// </summary>
public static class DataAlarmArgs
{
    public static AppSettingArgs AppSettings { get; set; } = new AppSettingArgs();

    public static ScutumContext? DbContext { get; set; }
}
