namespace Scutum.Integration.ThirdParty.Models
{
    /// <summary>
    /// 第三方同步结果
    /// </summary>
    public class ThirdPartyInvokeResult
    {
        public bool Success { get; set; } = false;

        public string Message { get; set; } = string.Empty;
    }
}
