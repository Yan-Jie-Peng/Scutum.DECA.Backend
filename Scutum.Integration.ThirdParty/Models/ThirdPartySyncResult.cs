namespace Scutum.Integration.ThirdParty.Models
{
    /// <summary>
    /// 第三方同步结果
    /// </summary>
    public class ThirdPartySyncResult
    {
        public string TriggerSource { get; set; } = string.Empty;

        public string BatchId { get; set; } = string.Empty;

        public int TotalCount { get; set; }

        public int SuccessCount { get; set; }

        public int FailCount { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
