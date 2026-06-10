using Scutum.Core;

namespace Scutum.Alarming;

/// <summary>
/// 报警模块全局配置（由宿主在启动时注入，用法对齐 <see cref="Scutum.IIoT.DataAcqArgs"/>）。
/// </summary>
public static class DataAlarmArgs
{
    public static AppSettingArgs AppSettings { get; set; } = new AppSettingArgs();
}
