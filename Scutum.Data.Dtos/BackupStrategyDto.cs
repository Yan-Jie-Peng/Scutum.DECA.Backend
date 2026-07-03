namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 数据库备份策略
    /// </summary>
    public class BackupStrategyDto
    {
        /// <summary>
        /// 策略名称
        /// </summary>
        public string BackupStrategyName { get; set; }

        /// <summary>
        /// 生效开始日期（yyyy-MM-dd）
        /// </summary>
        public string StartDateTime { get; set; }

        /// <summary>
        /// 生效结束日期（yyyy-MM-dd），空表示无结束日期
        /// </summary>
        public string EndDateTime { get; set; }

        /// <summary>
        /// 备份间隔天数
        /// </summary>
        public int IntervalDays { get; set; }

        /// <summary>
        /// 备份文件存放目录
        /// </summary>
        public string BackupFilePath { get; set; }

        /// <summary>
        /// 上次备份时间（yyyy-MM-dd HH:mm:ss）
        /// </summary>
        public string LastBackupDateTime { get; set; }
    }
}
