using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.Data.Models;
using Scutum.IIoT.Events;

namespace Scutum.Service.TagChange
{
    /// <summary>
    /// Tag 变更同步处理入口。当前：EquipmentStatus → Eq.EqStatus；后续可在此扩展更多同步规则。
    /// </summary>
    public sealed class TagChangeSyncHandler : ITagChangeHandler
    {
        private readonly ScutumContext _dbContext;
        private readonly ILogger<TagChangeSyncHandler> _logger;

        public TagChangeSyncHandler(ScutumContext dbContext, ILogger<TagChangeSyncHandler> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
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

            var dirty = false;
            foreach (var change in changes)
            {
                if (!tagIdToDigitalEntityId.TryGetValue(change.TagId, out var digitalEntityId))
                    continue;

                if (!eqsByDigitalEntityId.TryGetValue(digitalEntityId, out var matchedEqs))
                    continue;

                if (!TryParseStatus(change.NewValue, out var newStatus))
                {
                    _logger.LogWarning(
                        "TagChangeSyncHandler skip TagId={TagId}: invalid NewValue '{NewValue}'",
                        change.TagId,
                        change.NewValue);
                    continue;
                }

                foreach (var eq in matchedEqs)
                {
                    if (eq.EqStatus == newStatus)
                        continue;

                    eq.EqStatus = newStatus;
                    dirty = true;
                }
            }

            if (dirty)
                await _dbContext.SaveChangesAsync(ct);
        }

        private static bool TryParseStatus(string? value, out int status)
        {
            status = 0;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out status);
        }
    }
}
