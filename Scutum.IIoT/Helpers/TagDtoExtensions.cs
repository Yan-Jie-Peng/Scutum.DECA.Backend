using Scutum.Data.Dtos;

namespace Scutum.IIoT.Helpers
{
    /// <summary>
    /// TagDto 扩展方法，消除各 SBI 中重复的 TagDto 构造代码。
    /// </summary>
    public static class TagDtoExtensions
    {
        /// <summary>
        /// 基于模板 Tag 创建数据副本，仅设置实时值和状态，其余字段从模板浅拷贝。
        /// </summary>
        public static TagDto CloneForData(this TagDto template, string? realtimeValue, string status)
        {
            var copy = (TagDto)template.Clone();

            copy.RealtimeValue = realtimeValue;
            copy.Status = status;
            copy.LastUpdateTime = DateTime.Now;

            return copy;
        }

        /// <summary>
        /// 创建 Bad 状态副本（RealtimeValue = null, Status = "Bad"）。
        /// </summary>
        public static TagDto CloneAsBad(this TagDto template)
        {
            return template.CloneForData(null, "Bad");
        }
    }
}
