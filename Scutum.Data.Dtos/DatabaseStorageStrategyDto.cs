namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 数据库存储策略（备份 + 保存）
    /// </summary>
    public class DatabaseStorageStrategyDto
    {
        /// <summary>
        /// 备份策略
        /// </summary>
        public BackupStrategyDto BackupStrategy { get; set; }

        /// <summary>
        /// 保存策略
        /// </summary>
        public PreservationStrategyDto PreservationStrategy { get; set; }
    }
}
