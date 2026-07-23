namespace Scutum.IIoT.Events
{
    /// <summary>
    /// Tag 值真正变化后的最小事件载荷（不含 MES 实体）。
    /// </summary>
    public sealed class TagChangedEvent
    {
        public int TagId { get; init; }

        public int DeviceId { get; init; }

        public string TagFullName { get; init; } = string.Empty;

        public string? OldValue { get; init; }

        public string? NewValue { get; init; }

        /// <summary>
        /// 点质量状态（与 TagDto.Status 一致，如 Good/Bad）。
        /// </summary>
        public string Status { get; init; } = string.Empty;

        public DateTime Timestamp { get; init; }
    }
}
