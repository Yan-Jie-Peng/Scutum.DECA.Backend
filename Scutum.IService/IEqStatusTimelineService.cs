using System;
using System.Collections.Generic;

namespace Scutum.IService
{
    /// <summary>
    /// 设备状态时间线：故障、计划内停机、调试、采集点四层叠加后写入 EqStatusConcat。
    /// </summary>
    public interface IEqStatusTimelineService
    {
        /// <summary>
        /// 清空并重写 [fromDate, toDate] 与当前时间重叠的 EqStatusConcat。窗口盖住当前时间时同步 Eq.EqStatus。
        /// </summary>
        void RebuildRange(DateOnly fromDate, DateOnly toDate);

        /// <summary>
        /// 采集点变化时刷新当前状态。非 3010/3020/3040 保持原值；更高优先级覆盖点位值。
        /// </summary>
        void ApplyLiveTagValues(IReadOnlyList<(int EqId, string RawValue)> ordered);
    }
}
