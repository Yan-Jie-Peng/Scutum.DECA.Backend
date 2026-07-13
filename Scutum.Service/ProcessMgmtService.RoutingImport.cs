using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public partial class ProcessMgmtService
    {
        private sealed class RoutingImportBatchContext
        {
            public Dictionary<string, int> ProductRoutingCache { get; } = new(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, (int RowIndex, int? SortNo, RoutingImportResultDto Result)> SeenOperationKeys { get; } = new(StringComparer.OrdinalIgnoreCase);
            public Dictionary<int, List<(int RowIndex, int OperationId)>> RoutingImportOperations { get; } = new();
        }

        private sealed class RoutingImportLookup
        {
            public Dictionary<string, Inventory> Inventories { get; init; }
            public Dictionary<string, int> Areas { get; init; }
            public List<WorkCenter> WorkCenters { get; init; }
            public Dictionary<string, Tooling> Toolings { get; init; }
        }

        public RoutingImportBatchResultDto ImportRoutingRows(RoutingImportRequestDto request)
        {
            if (request == null)
                throw new BusinessException("导入请求不能为空");
            if (request.UserId <= 0)
                throw new BusinessException("操作人不能为空");
            if (request.Rows == null || request.Rows.Count == 0)
                throw new BusinessException("导入数据不能为空");

            var lookup = BuildRoutingImportLookup(request.Rows);
            var batch = new RoutingImportBatchContext();
            var items = new List<RoutingImportResultDto>(request.Rows.Count);

            foreach (var row in request.Rows)
            {
                var result = ImportRoutingRow(request, row, lookup, batch);
                items.Add(result);
            }

            return new RoutingImportBatchResultDto
            {
                TotalCount = items.Count,
                SuccessCount = items.Count(i => i.Success),
                FailCount = items.Count(i => !i.Success),
                Items = items
            };
        }

        private RoutingImportResultDto ImportRoutingRow(
            RoutingImportRequestDto request,
            RoutingImportRowDto row,
            RoutingImportLookup lookup,
            RoutingImportBatchContext batch)
        {
            var result = new RoutingImportResultDto
            {
                RowIndex = row.RowIndex,
                SortNo = row.SortNo,
                Success = false,
                Action = "None",
                RoutingAction = "None",
                ProductCode = row.ProductCode?.Trim(),
                ProcessName = row.ProcessName?.Trim()
            };

            var duplicateKey = BuildOperationKey(row.ProductCode, row.ProcessName);
            if (!string.IsNullOrEmpty(duplicateKey) && batch.SeenOperationKeys.TryGetValue(duplicateKey, out var firstSeen))
            {
                result.ConflictRowIndex = firstSeen.RowIndex;
                result.ConflictSortNo = firstSeen.SortNo;
                result.Errors.Add(
                    $"同批次内产品+工序重复，与第 {firstSeen.RowIndex} 行冲突（产品: {result.ProductCode}，工序: {result.ProcessName}）");
                firstSeen.Result.Warnings.Add(
                    $"第 {row.RowIndex} 行与本行产品+工序重复，已按规则拒绝");
                return result;
            }

            var errors = ValidateRoutingImportRow(row);
            if (errors.Count > 0)
            {
                result.Errors.AddRange(errors);
                return result;
            }

            if (!lookup.Inventories.TryGetValue(result.ProductCode, out var inventory))
            {
                result.Errors.Add($"产品编码不存在: {result.ProductCode}");
                return result;
            }

            int? areaId = null;
            if (!string.IsNullOrWhiteSpace(row.AreaCode))
            {
                var areaCode = row.AreaCode.Trim();
                if (!lookup.Areas.TryGetValue(areaCode, out var resolvedAreaId))
                {
                    result.Errors.Add($"区域编码不存在: {areaCode}");
                    return result;
                }
                areaId = resolvedAreaId;
            }

            if (!string.IsNullOrWhiteSpace(row.ProductName)
                && !string.Equals(row.ProductName.Trim(), inventory.InventoryName, StringComparison.OrdinalIgnoreCase))
            {
                result.Warnings.Add("产品名称与系统不一致");
            }

            var workCenterCodes = SplitImportCodes(row.WorkCenters);
            var workCenterIds = new List<int>();
            foreach (var code in workCenterCodes)
            {
                var workCenter = lookup.WorkCenters.FirstOrDefault(w =>
                    string.Equals(w.WorkCenterCode, code, StringComparison.OrdinalIgnoreCase)
                    && (!areaId.HasValue || w.AreaId == areaId.Value));

                if (workCenter == null)
                {
                    result.Errors.Add(areaId.HasValue
                        ? $"适用机台未找到: {code}（WorkCenterCode，区域: {row.AreaCode?.Trim()}）"
                        : $"适用机台未找到: {code}（WorkCenterCode）");
                    return result;
                }
                workCenterIds.Add(workCenter.WorkCenterId);
            }

            var moldCodes = SplitImportCodes(row.Molds);
            var toolings = new List<Tooling>();
            foreach (var moldCode in moldCodes)
            {
                if (!lookup.Toolings.TryGetValue(moldCode, out var tooling))
                {
                    result.Errors.Add($"适用模具不存在: {moldCode}");
                    return result;
                }
                toolings.Add(tooling);
            }

            if (row.CavityCount.HasValue && toolings.Count == 0)
            {
                result.Errors.Add("填写穴数时必须指定模具");
                return result;
            }

            if (row.CavityCount.HasValue && toolings.Count > 1)
            {
                result.Errors.Add("填写穴数时模具只能指定一个");
                return result;
            }

            if (row.CavityCount.HasValue && row.CavityCount.Value <= 0)
            {
                result.Errors.Add("穴数必须大于 0");
                return result;
            }

            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                var routingInfo = ResolveTargetRoutingForImport(request, inventory, batch);
                result.RoutingId = routingInfo.RoutingId;
                result.RoutingVersion = routingInfo.RoutingVersion;
                result.RoutingAction = routingInfo.RoutingAction;

                var operationInfo = UpsertRoutingOperationFromImport(row, routingInfo.RoutingId);
                result.OperationId = operationInfo.OperationId;
                result.Action = operationInfo.IsCreated ? "Created" : "Updated";

                SyncRoutingOperationSequence(routingInfo.RoutingId, row.RowIndex, operationInfo.OperationId, batch);

                SyncRoutingCenterAsgmt(operationInfo.OperationId, workCenterIds);
                if (toolings.Count > 0)
                    SyncDefaultStepTooling(operationInfo.OperationId, result.ProcessName, toolings);
                else
                    RemoveDefaultStepWhenNoTooling(operationInfo.OperationId);

                if (row.CavityCount.HasValue)
                {
                    UpdateMoldCavityFromImport(toolings[0], inventory.InventoryId, row.CavityCount.Value);
                    result.MoldCavityUpdated = true;
                }

                _DbContext.SaveChanges();
                ts.Commit();

                result.Success = true;
                if (!string.IsNullOrEmpty(duplicateKey))
                {
                    batch.SeenOperationKeys[duplicateKey] = (row.RowIndex, row.SortNo, result);
                }
            }
            catch (BusinessException ex)
            {
                ts.Rollback();
                result.Errors.Add(ex.Message);
            }
            catch (Exception ex)
            {
                ts.Rollback();
                result.Errors.Add($"导入失败: {ex.Message}");
            }

            return result;
        }

        private RoutingImportLookup BuildRoutingImportLookup(IReadOnlyList<RoutingImportRowDto> rows)
        {
            var productCodes = rows
                .Select(r => r.ProductCode?.Trim())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var areaCodes = rows
                .Select(r => r.AreaCode?.Trim())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var workCenterCodes = rows
                .SelectMany(r => SplitImportCodes(r.WorkCenters))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var moldCodes = rows
                .SelectMany(r => SplitImportCodes(r.Molds))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var inventories = productCodes.Count == 0
                ? new Dictionary<string, Inventory>(StringComparer.OrdinalIgnoreCase)
                : _DbContext.Inventory.AsNoTracking()
                    .Where(i => productCodes.Contains(i.InventoryCode))
                    .ToList()
                    .GroupBy(i => i.InventoryCode, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var areas = areaCodes.Count == 0
                ? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
                : _DbContext.Area.AsNoTracking()
                    .Where(a => areaCodes.Contains(a.AreaCode))
                    .ToList()
                    .GroupBy(a => a.AreaCode, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First().AreaId, StringComparer.OrdinalIgnoreCase);

            var workCenters = workCenterCodes.Count == 0
                ? new List<WorkCenter>()
                : _DbContext.WorkCenter.AsNoTracking()
                    .Where(w => workCenterCodes.Contains(w.WorkCenterCode))
                    .ToList();

            var toolings = moldCodes.Count == 0
                ? new Dictionary<string, Tooling>(StringComparer.OrdinalIgnoreCase)
                : _DbContext.Tooling.AsNoTracking()
                    .Where(t => moldCodes.Contains(t.ToolingCode))
                    .ToList()
                    .GroupBy(t => t.ToolingCode, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            return new RoutingImportLookup
            {
                Inventories = inventories,
                Areas = areas,
                WorkCenters = workCenters,
                Toolings = toolings
            };
        }

        private static List<string> ValidateRoutingImportRow(RoutingImportRowDto row)
        {
            var errors = new List<string>();

            if (row.RowIndex <= 0)
                errors.Add("RowIndex 必须大于 0");

            if (string.IsNullOrWhiteSpace(row.ProductCode))
                errors.Add("产品编码不能为空");

            if (string.IsNullOrWhiteSpace(row.ProcessName))
                errors.Add("工序名称不能为空");

            if (row.BeforeDuration.HasValue && row.BeforeDuration.Value < 0)
                errors.Add("生产前准备时间不能为负数");

            if (row.AutoDurationBy.HasValue && row.AutoDurationBy.Value < 0)
                errors.Add("单件机器加工时间不能为负数");

            if (row.ManualDurationBy.HasValue && row.ManualDurationBy.Value < 0)
                errors.Add("单件人工参与时间不能为负数");

            if (row.AfterDuration.HasValue && row.AfterDuration.Value < 0)
                errors.Add("生产后处理时间不能为负数");

            return errors;
        }

        private static string BuildOperationKey(string productCode, string processName)
        {
            var product = productCode?.Trim();
            var process = processName?.Trim();
            if (string.IsNullOrEmpty(product) || string.IsNullOrEmpty(process))
                return null;
            return $"{product}|{process}";
        }

        private static List<string> SplitImportCodes(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();

            return value.Split(new[] { ',', '，', ';', '；' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private sealed class TargetRoutingInfo
        {
            public int RoutingId { get; init; }
            public string RoutingVersion { get; init; }
            public string RoutingAction { get; init; }
        }

        private TargetRoutingInfo ResolveTargetRoutingForImport(
            RoutingImportRequestDto request,
            Inventory inventory,
            RoutingImportBatchContext batch)
        {
            var productCode = inventory.InventoryCode;
            if (batch.ProductRoutingCache.TryGetValue(productCode, out var cachedRoutingId))
            {
                var cached = _DbContext.Routing.AsNoTracking()
                    .Where(r => r.RoutingId == cachedRoutingId)
                    .Select(r => new { r.RoutingId, r.RoutingVersion })
                    .FirstOrDefault()
                    ?? throw new BusinessException("批次缓存的工艺路线不存在");

                return new TargetRoutingInfo
                {
                    RoutingId = cached.RoutingId,
                    RoutingVersion = cached.RoutingVersion,
                    RoutingAction = "None"
                };
            }

            var designStatus = RoutingStatus.Design.ToInt32();
            var designRouting = _DbContext.Routing
                .FirstOrDefault(r => r.ProductId == inventory.InventoryId && r.RoutingStatus == designStatus);

            if (designRouting != null)
            {
                batch.ProductRoutingCache[productCode] = designRouting.RoutingId;
                return new TargetRoutingInfo
                {
                    RoutingId = designRouting.RoutingId,
                    RoutingVersion = designRouting.RoutingVersion,
                    RoutingAction = "None"
                };
            }

            var routings = _DbContext.Routing
                .Where(r => r.ProductId == inventory.InventoryId)
                .ToList();

            if (routings.Count > 0)
            {
                var source = routings
                    .OrderByDescending(r => ParseRoutingVersionSortKey(r.RoutingVersion))
                    .ThenByDescending(r => r.RoutingId)
                    .First();

                var routingDesignNo = string.IsNullOrWhiteSpace(source.RoutingDesignNo)
                    ? productCode
                    : source.RoutingDesignNo;
                var routingName = string.IsNullOrWhiteSpace(source.RoutingName)
                    ? $"{inventory.InventoryName}工艺路线"
                    : source.RoutingName;
                var newVersion = NextRoutingVersion(routings.Select(r => r.RoutingVersion));

                var newRoutingId = CloneRoutingAsNewVersion(
                    source,
                    inventory.InventoryId,
                    newVersion,
                    routingDesignNo,
                    routingName,
                    request.UserId);

                batch.ProductRoutingCache[productCode] = newRoutingId;
                return new TargetRoutingInfo
                {
                    RoutingId = newRoutingId,
                    RoutingVersion = newVersion,
                    RoutingAction = "VersionCreated"
                };
            }

            var initialVersion = "1.0";
            var routingType = request.DefaultRoutingType ?? RoutingType.StandardRouting.ToInt32();
            var routingScope = request.DefaultRoutingScope ?? RoutingScope.MassProduction​.ToInt32();
            var newRouting = new Routing
            {
                ProductId = inventory.InventoryId,
                RoutingName = $"{inventory.InventoryName}工艺路线",
                RoutingDesignNo = productCode,
                RoutingType = routingType,
                RoutingScope = routingScope,
                RoutingStatus = designStatus,
                RoutingVersion = initialVersion,
                DesignedBy = request.UserId,
                DesignedAt = DateTime.Now,
                Memo = "导入创建"
            };
            _DbContext.Routing.Add(newRouting);
            _DbContext.SaveChanges();

            batch.ProductRoutingCache[productCode] = newRouting.RoutingId;
            return new TargetRoutingInfo
            {
                RoutingId = newRouting.RoutingId,
                RoutingVersion = initialVersion,
                RoutingAction = "RoutingCreated"
            };
        }

        private static (int Major, int Minor) ParseRoutingVersionSortKey(string version)
        {
            if (TryParseRoutingVersion(version, out var major, out var minor))
                return (major, minor);
            return (0, 0);
        }

        private static bool TryParseRoutingVersion(string version, out int major, out int minor)
        {
            major = 0;
            minor = 0;
            if (string.IsNullOrWhiteSpace(version))
                return false;

            var parts = version.Trim().Split('.');
            if (parts.Length >= 2
                && int.TryParse(parts[0], out major)
                && int.TryParse(parts[1], out minor))
                return true;

            if (parts.Length == 1 && int.TryParse(parts[0], out major))
            {
                minor = 0;
                return true;
            }

            return false;
        }

        private static string NextRoutingVersion(IEnumerable<string> versions)
        {
            var maxMajor = 0;
            var maxMinor = 0;
            foreach (var version in versions)
            {
                if (!TryParseRoutingVersion(version, out var major, out var minor))
                    continue;

                if (major > maxMajor || (major == maxMajor && minor > maxMinor))
                {
                    maxMajor = major;
                    maxMinor = minor;
                }
            }

            return $"{maxMajor}.{maxMinor + 1}";
        }

        private int CloneRoutingAsNewVersion(
            Routing source,
            int productId,
            string newVersion,
            string routingDesignNo,
            string routingName,
            int userId)
        {
            var now = DateTime.Now;
            var newRouting = new Routing
            {
                ProductId = productId,
                RoutingName = routingName,
                RoutingDesignNo = routingDesignNo,
                RoutingType = source.RoutingType,
                RoutingScope = source.RoutingScope,
                RoutingStatus = RoutingStatus.Design.ToInt32(),
                RoutingVersion = newVersion,
                DesignedBy = userId,
                DesignedAt = now,
                Memo = $"自版本 {source.RoutingVersion} 导入升版"
            };
            _DbContext.Routing.Add(newRouting);
            _DbContext.SaveChanges();

            var sourceOps = _DbContext.RoutingOperation
                .Where(o => o.RoutingId == source.RoutingId)
                .OrderBy(o => o.OperationSn)
                .ToList();

            var opIdMap = new Dictionary<int, int>();
            foreach (var srcOp in sourceOps)
            {
                var newOp = new RoutingOperation
                {
                    RoutingId = newRouting.RoutingId,
                    OperationExecMode = srcOp.OperationExecMode,
                    OperationName = srcOp.OperationName,
                    OperationSn = srcOp.OperationSn,
                    SetupTime = srcOp.SetupTime,
                    TeardownTime = srcOp.TeardownTime,
                    RunTime = srcOp.RunTime,
                    LaborTime = srcOp.LaborTime,
                    StandardTime = srcOp.StandardTime,
                    Memo = srcOp.Memo
                };
                _DbContext.RoutingOperation.Add(newOp);
                _DbContext.SaveChanges();
                opIdMap[srcOp.OperationId] = newOp.OperationId;
            }

            var sourceOpIds = sourceOps.Select(o => o.OperationId).ToList();
            var sourceNodes = _DbContext.RoutingOpNode
                .Where(n => sourceOpIds.Contains(n.CurrentOpId))
                .ToList();
            foreach (var node in sourceNodes)
            {
                if (!opIdMap.TryGetValue(node.CurrentOpId, out var newCurrentOpId))
                    continue;
                if (!opIdMap.TryGetValue(node.ParentOpId, out var newParentOpId))
                    continue;

                _DbContext.RoutingOpNode.Add(new RoutingOpNode
                {
                    CurrentOpId = newCurrentOpId,
                    ParentOpId = newParentOpId
                });
            }
            _DbContext.SaveChanges();

            foreach (var srcOp in sourceOps)
            {
                if (!opIdMap.TryGetValue(srcOp.OperationId, out var newOpId))
                    continue;

                var centerAsgmts = _DbContext.RoutingCenterAsgmt
                    .Where(c => c.OperationId == srcOp.OperationId)
                    .ToList();
                foreach (var center in centerAsgmts)
                {
                    _DbContext.RoutingCenterAsgmt.Add(new RoutingCenterAsgmt
                    {
                        OperationId = newOpId,
                        WorkCenterId = center.WorkCenterId
                    });
                }

                var paramAsgmts = _DbContext.RoutingParamAsgmt
                    .Where(p => p.OperationId == srcOp.OperationId)
                    .ToList();
                foreach (var param in paramAsgmts)
                {
                    _DbContext.RoutingParamAsgmt.Add(new RoutingParamAsgmt
                    {
                        OperationId = newOpId,
                        ParamId = param.ParamId,
                        ParamValue = param.ParamValue
                    });
                }

                var sourceSteps = _DbContext.OperationStep
                    .Where(s => s.OperationId == srcOp.OperationId)
                    .OrderBy(s => s.StepSn)
                    .ToList();
                foreach (var srcStep in sourceSteps)
                {
                    var newStep = new OperationStep
                    {
                        OperationId = newOpId,
                        StepName = srcStep.StepName,
                        StepSn = srcStep.StepSn,
                        Memo = srcStep.Memo
                    };
                    _DbContext.OperationStep.Add(newStep);
                    _DbContext.SaveChanges();

                    var unitAsgmts = _DbContext.RoutingUnitAsgmt
                        .Where(u => u.StepId == srcStep.StepId)
                        .ToList();
                    foreach (var unit in unitAsgmts)
                    {
                        _DbContext.RoutingUnitAsgmt.Add(new RoutingUnitAsgmt
                        {
                            StepId = newStep.StepId,
                            WorkUnitId = unit.WorkUnitId
                        });
                    }

                    var toolingAsgmts = _DbContext.RoutingToolingAsgmt
                        .Where(t => t.StepId == srcStep.StepId)
                        .ToList();
                    foreach (var tooling in toolingAsgmts)
                    {
                        _DbContext.RoutingToolingAsgmt.Add(new RoutingToolingAsgmt
                        {
                            StepId = newStep.StepId,
                            ToolingId = tooling.ToolingId,
                            ToolingTypeId = tooling.ToolingTypeId
                        });
                    }
                }
            }

            _DbContext.SaveChanges();
            return newRouting.RoutingId;
        }

        private sealed class OperationUpsertInfo
        {
            public int OperationId { get; init; }
            public bool IsCreated { get; init; }
        }

        private OperationUpsertInfo UpsertRoutingOperationFromImport(RoutingImportRowDto row, int routingId)
        {
            var processName = row.ProcessName.Trim();
            var setupTime = row.BeforeDuration ?? 0;
            var runTime = row.AutoDurationBy ?? 0;
            var laborTime = row.ManualDurationBy ?? 0;
            var teardownTime = row.AfterDuration ?? 0;

            var operation = _DbContext.RoutingOperation
                .FirstOrDefault(o => o.RoutingId == routingId && o.OperationName == processName);

            var isCreated = operation == null;
            if (isCreated)
            {
                operation = new RoutingOperation
                {
                    RoutingId = routingId,
                    OperationName = processName,
                    OperationExecMode = 0,
                    OperationSn = 1,
                    Memo = ""
                };
                _DbContext.RoutingOperation.Add(operation);
            }

            operation.SetupTime = setupTime;
            operation.RunTime = 0;
            operation.LaborTime = laborTime;
            operation.TeardownTime = teardownTime;
            operation.StandardTime = runTime;

            _DbContext.SaveChanges();
            return new OperationUpsertInfo
            {
                OperationId = operation.OperationId,
                IsCreated = isCreated
            };
        }

        private void SyncRoutingOperationSequence(
            int routingId,
            int rowIndex,
            int operationId,
            RoutingImportBatchContext batch)
        {
            if (!batch.RoutingImportOperations.TryGetValue(routingId, out var importedOperations))
            {
                importedOperations = new List<(int RowIndex, int OperationId)>();
                batch.RoutingImportOperations[routingId] = importedOperations;
            }

            if (!importedOperations.Any(o => o.OperationId == operationId))
                importedOperations.Add((rowIndex, operationId));

            _DbContext.SaveChanges();

            var batchOrdered = importedOperations.OrderBy(o => o.RowIndex).ToList();
            var batchOpIds = batchOrdered.Select(o => o.OperationId).ToList();
            var batchOpIdSet = batchOpIds.ToHashSet();

            var otherOpIds = _DbContext.RoutingOperation
                .Where(o => o.RoutingId == routingId && !batchOpIdSet.Contains(o.OperationId))
                .OrderBy(o => o.OperationSn)
                .Select(o => o.OperationId)
                .ToList();

            var finalOrder = otherOpIds.Concat(batchOpIds).ToList();

            for (var i = 0; i < finalOrder.Count; i++)
            {
                var op = _DbContext.RoutingOperation.First(o => o.OperationId == finalOrder[i]);
                op.OperationSn = i + 1;
            }

            for (var i = 1; i < finalOrder.Count; i++)
            {
                var currentOpId = finalOrder[i];
                var parentOpId = finalOrder[i - 1];

                var node = _DbContext.RoutingOpNode
                    .FirstOrDefault(n => n.CurrentOpId == currentOpId);

                if (node != null)
                    node.ParentOpId = parentOpId;
                else
                {
                    _DbContext.RoutingOpNode.Add(new RoutingOpNode
                    {
                        CurrentOpId = currentOpId,
                        ParentOpId = parentOpId
                    });
                }
            }
        }

        private void SyncRoutingCenterAsgmt(int operationId, IReadOnlyList<int> workCenterIds)
        {
            var targetIds = workCenterIds
                .Distinct()
                .ToHashSet();

            var existing = _DbContext.RoutingCenterAsgmt
                .Where(c => c.OperationId == operationId)
                .ToList();

            foreach (var item in existing.Where(c => !targetIds.Contains(c.WorkCenterId)))
                _DbContext.RoutingCenterAsgmt.Remove(item);

            var existingIds = existing.Select(c => c.WorkCenterId).ToHashSet();
            foreach (var workCenterId in targetIds.Where(id => !existingIds.Contains(id)))
            {
                _DbContext.RoutingCenterAsgmt.Add(new RoutingCenterAsgmt
                {
                    OperationId = operationId,
                    WorkCenterId = workCenterId
                });
            }
        }

        private OperationStep GetOrCreateDefaultStep(int operationId, string processName)
        {
            var step = _DbContext.OperationStep
                .FirstOrDefault(s => s.OperationId == operationId && s.StepSn == 1);

            if (step != null)
                return step;

            step = new OperationStep
            {
                OperationId = operationId,
                StepSn = 1,
                StepName = string.IsNullOrWhiteSpace(processName) ? "默认工步" : processName.Trim(),
                Memo = string.Empty
            };
            _DbContext.OperationStep.Add(step);
            _DbContext.SaveChanges();
            return step;
        }

        private void RemoveDefaultStepWhenNoTooling(int operationId)
        {
            var step = _DbContext.OperationStep
                .FirstOrDefault(s => s.OperationId == operationId && s.StepSn == 1);
            if (step == null)
                return;

            var existingTools = _DbContext.RoutingToolingAsgmt
                .Where(t => t.StepId == step.StepId)
                .ToList();
            if (existingTools.Count > 0)
                _DbContext.RoutingToolingAsgmt.RemoveRange(existingTools);

            var existingUnits = _DbContext.RoutingUnitAsgmt
                .Where(u => u.StepId == step.StepId)
                .ToList();
            if (existingUnits.Count > 0)
                _DbContext.RoutingUnitAsgmt.RemoveRange(existingUnits);

            _DbContext.OperationStep.Remove(step);
        }

        private void SyncDefaultStepTooling(int operationId, string processName, IReadOnlyList<Tooling> toolings)
        {
            if (toolings.Count == 0)
                return;

            var step = GetOrCreateDefaultStep(operationId, processName);
            var targetToolingIds = toolings
                .Select(t => t.ToolingId)
                .Distinct()
                .ToHashSet();

            var existingTools = _DbContext.RoutingToolingAsgmt
                .Where(t => t.StepId == step.StepId)
                .ToList();

            foreach (var existing in existingTools.Where(t => !targetToolingIds.Contains(t.ToolingId)))
                _DbContext.RoutingToolingAsgmt.Remove(existing);

            var existingIds = existingTools.Select(t => t.ToolingId).ToHashSet();
            foreach (var tooling in toolings.Where(t => !existingIds.Contains(t.ToolingId)))
            {
                _DbContext.RoutingToolingAsgmt.Add(new RoutingToolingAsgmt
                {
                    StepId = step.StepId,
                    ToolingId = tooling.ToolingId,
                    ToolingTypeId = tooling.ToolingTypeId
                });
            }
        }

        private void UpdateMoldCavityFromImport(Tooling tooling, int inventoryId, decimal cavityCount)
        {
            var mold = _DbContext.InjectionMold.FirstOrDefault(m => m.ToolingId == tooling.ToolingId);
            if (mold == null)
            {
                mold = new InjectionMold
                {
                    ToolingId = tooling.ToolingId,
                    CavityQty = cavityCount,
                    UsefulCavityQty = cavityCount
                };
                _DbContext.InjectionMold.Add(mold);
                _DbContext.SaveChanges();
                return;
            }

            if (mold.IsCavityMgtByProduct)
            {
                var cavity = _DbContext.InjectionMoldCavity
                    .FirstOrDefault(c => c.InjectionMoldId == mold.InjectionMoldId && c.InventoryId == inventoryId);

                if (cavity == null)
                {
                    _DbContext.InjectionMoldCavity.Add(new InjectionMoldCavity
                    {
                        InjectionMoldId = mold.InjectionMoldId,
                        InventoryId = inventoryId,
                        CavityQty = cavityCount,
                        UsefulCavityQty = cavityCount
                    });
                }
                else
                {
                    cavity.CavityQty = cavityCount;
                    cavity.UsefulCavityQty = cavityCount;
                }
            }
            else
            {
                mold.CavityQty = cavityCount;
                mold.UsefulCavityQty = cavityCount;
            }
        }
    }
}
