using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scutum.Data.Models;
using Scutum.IIoT.Events;
using Scutum.IService;

namespace Scutum.Service.TagChange
{
    /// <summary>
    /// Tag 变更同步处理入口。当前：EquipmentStatus → Eq.EqStatus；后续可在此扩展更多同步规则。
    /// </summary>
    public sealed class TagChangeSyncHandler : ITagChangeHandler
    {
        private readonly ScutumContext _dbContext;
        private readonly IEqStatusTimelineService _eqStatusTimeline;

        public TagChangeSyncHandler(ScutumContext dbContext, IEqStatusTimelineService eqStatusTimeline)
        {
            _dbContext = dbContext;
            _eqStatusTimeline = eqStatusTimeline;
        }

        public async Task HandleAsync(IReadOnlyList<TagChangedEvent> changes, CancellationToken ct)
        {
            if (changes == null || changes.Count == 0)
                return;

            var tagIds = changes.Select(c => c.TagId).Distinct().ToList();
            if (tagIds.Count == 0)
                return;

            var statusParams = await _dbContext.DigitalEntityParamItem
                .AsNoTracking()
                .Include(a => a.Param)
                .Where(a => tagIds.Contains(a.TagId) && a.Param.ParamCode == "EquipmentStatus")
                .ToListAsync(ct);

            if (statusParams.Count == 0)
                return;

            var tagIdToDigitalEntityId = statusParams
                .GroupBy(a => a.TagId)
                .ToDictionary(g => g.Key, g => g.First().DigitalEntityId);

            var digitalEntityIds = tagIdToDigitalEntityId.Values.Distinct().ToList();
            var eqs = await _dbContext.Eq
                .Where(e => digitalEntityIds.Contains(e.DigitalEntityId))
                .ToListAsync(ct);

            if (eqs.Count == 0)
                return;

            var eqsByDigitalEntityId = eqs
                .GroupBy(e => e.DigitalEntityId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var updates = new List<(int EqId, string RawValue)>();
            foreach (var change in changes.OrderBy(c => c.Timestamp))
            {
                if (!tagIdToDigitalEntityId.TryGetValue(change.TagId, out var digitalEntityId))
                    continue;

                if (!eqsByDigitalEntityId.TryGetValue(digitalEntityId, out var matchedEqs))
                    continue;

                foreach (var eq in matchedEqs)
                    updates.Add((eq.EqId, change.NewValue));
            }

            if (updates.Count == 0)
                return;

            _eqStatusTimeline.ApplyLiveTagValues(updates);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
