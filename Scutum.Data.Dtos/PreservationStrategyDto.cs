namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 数据库备份保存策略
    /// </summary>
    public class PreservationStrategyDto
    {
        /// <summary>
        /// 策略名称
        /// </summary>
        public string PreservationStrategyName { get; set; }

        /// <summary>
        /// 备份文件保留天数
        /// </summary>
        public int RetentionDays { get; set; }
    }
}
