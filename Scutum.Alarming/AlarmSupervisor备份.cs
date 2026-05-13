using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IIoT;

namespace Scutum.Alarming;

/// <summary>
/// 报警监控主线程：定时扫描报警源，满足条件写入 ts_alarm 并执行处理器与策略。
/// </summary>
public class AlarmSupervisor备份
{
    private readonly ScutumContext _dbContext;
    private readonly DataSupervisor _dataSupervisor;

    private readonly ConcurrentDictionary<(int paramSource, int paramSourceId, int paramId), int> _paramTagIdCache = new();

    private readonly TimeSpan _scanInterval = TimeSpan.FromSeconds(2);
    private CancellationTokenSource? _cts;
    private Task? _loopTask;

    // KPI/Indicator 计算表达式里用到的占位符：{TagName}
    private static readonly Regex PlaceholderRegex = new(@"\{(?<name>[^{}]+)\}", RegexOptions.Compiled);

    public AlarmSupervisor备份(ScutumContext dbContext, DataSupervisor dataSupervisor)
    {
        _dbContext = dbContext;
        _dataSupervisor = dataSupervisor;
    }


    public void Init()
    {
        // 当前实现为惰性加载（每次扫描按最新配置评估）。
    }

    public void Startup()
    {
        if (_cts != null) return;
        _cts = new CancellationTokenSource();
        _loopTask = Task.Run(() => LoopAsync(_cts.Token));
    }

    public void Shutdown()
    {
        if (_cts == null) return;

        try
        {
            _cts.Cancel();
            _loopTask?.Wait(TimeSpan.FromSeconds(10));
        }
        catch
        {
            // ignore
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            _loopTask = null;
        }
    }

    private async Task LoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                await EvaluateOnceAsync(token).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"[AlarmSupervisor] EvaluateOnceAsync exception: {ex.Message}");
            }

            try
            {
                await Task.Delay(_scanInterval, token).ConfigureAwait(false);
            }
            catch (TaskCanceledException)
            {
                // normal
            }
        }
    }

    private async Task EvaluateOnceAsync(CancellationToken token)
    {
        // 说明：为保证正确性，这里每次扫描都按最新配置加载一次告警结构；
        // 若告警配置量很大，可以后续改为缓存 + 配置变更刷新。
        var alarms = await _dbContext.Alarm.AsNoTracking()
            .Include(a => a.AlarmSource)
                .ThenInclude(s => s.ParamAlarmSetting).ThenInclude(p => p.Param)
            .Include(a => a.AlarmSource)
                .ThenInclude(s => s.AndonAlarmSetting).ThenInclude(p => p.Param)
            .Include(a => a.AlarmSource)
                .ThenInclude(s => s.AndonAlarmSetting).ThenInclude(p => p.AndonType)
            .Include(a => a.AlarmSource)
                .ThenInclude(s => s.IndicatorAlarmSetting).ThenInclude(p => p.Indicator)
            .Include(a => a.AlarmPolicy)
                .ThenInclude(p => p.CrossRptPolicy)
            .Include(a => a.AlarmPolicy)
                .ThenInclude(p => p.HaltExecPolicy)
            .Include(a => a.AlarmMsgHandler)
                .ThenInclude(h => h.AlarmMsgToUser)
            .Include(a => a.AlarmIoHandler)
            .ToListAsync(token)
            .ConfigureAwait(false);

        if (alarms.Count == 0)
            return;

        // DataPool 可能尚未初始化完成
        var dataPool = DataPool.Instance;
        if (dataPool.NewestTagList.Count == 0 && dataPool.OriginalTagList.Count == 0)
        {
            return;
        }

        var now = DateTime.UtcNow;

        foreach (var alarm in alarms)
        {
            if (token.IsCancellationRequested) break;
            if (alarm.AlarmSource == null) continue;

            // 1) 评估报警源条件
            var eval = TryEvaluateAlarmCondition(alarm);
            if (eval == null)
            {
                // 条件无法评估（缺参数/缺实时值/缺表达式），跳过本轮
                continue;
            }

            var condMet = eval.Value.CondMet;
            var condValue = eval.Value.CondValue;
            var template = eval.Value.Template;

            // 2) 维护 ts_alarm 状态，并依据 OneTime/Continuous 触发基础处理器
            var lastState = await _dbContext.ts_alarm.AsNoTracking()
                .Where(t => t.alarmid == alarm.AlarmId)
                .OrderByDescending(t => t.timestamp)
                .Select(t => new { t.alarmon, t.timestamp })
                .FirstOrDefaultAsync(token)
                .ConfigureAwait(false);

            if (condMet)
            {
                _dbContext.ts_alarm.Add(new ts_alarm
                {
                    alarmid = alarm.AlarmId,
                    alarmon = true,
                    timestamp = now
                });
                await _dbContext.SaveChangesAsync(token).ConfigureAwait(false);

                bool triggeredByType;
                if ((AlarmType)alarm.AlarmType == AlarmType.OneTime)
                {
                    triggeredByType = lastState == null || !lastState.alarmon;
                }
                else
                {
                    triggeredByType = true; // Continuous
                }

                // 2.1) AlarmType 触发基础处理器（msg/io）
                if (triggeredByType)
                {
                    // 先执行消息（AlarmMsgHandler）
                    foreach (var msgHandler in alarm.AlarmMsgHandler)
                    {
                        var recipients = msgHandler.AlarmMsgToUser?.Select(x => x.UserId).Distinct().ToList()
                                         ?? new List<int>();
                        if (recipients.Count == 0) continue;

                        SendMessage(msgHandler, recipients, alarm, template, condValue);
                    }

                    // 再执行 IO（AlarmIoHandler）
                    foreach (var ioHandler in alarm.AlarmIoHandler)
                    {
                        ExecuteIoWrite(ioHandler.TagId, ioHandler.TagValue);
                    }
                }

                // 2.2) AlarmPolicy：超次/超时触发 CrossRptPolicy / HaltExecPolicy
                foreach (var policy in alarm.AlarmPolicy)
                {
                    if (!await IsAlarmPolicyTriggeredAsync(alarm.AlarmId, policy, now, token).ConfigureAwait(false))
                        continue;

                    // CrossRptPolicy -> 发送消息（按策略指定人员）
                    var crossRecipients = policy.CrossRptPolicy?.Select(x => x.UserId).Distinct().ToList()
                                            ?? new List<int>();
                    if (crossRecipients.Count > 0 && alarm.AlarmMsgHandler != null)
                    {
                        foreach (var msgHandler in alarm.AlarmMsgHandler)
                        {
                            SendMessage(msgHandler, crossRecipients, alarm, template, condValue, policy);
                        }
                    }

                    // HaltExecPolicy -> IO 写入（按策略 TagId/TagValue）
                    if (policy.HaltExecPolicy != null)
                    {
                        foreach (var hep in policy.HaltExecPolicy)
                        {
                            ExecuteIoWrite(hep.TagId, hep.TagValue);
                        }
                    }
                }
            }
            else
            {
                // 条件不满足时：只在状态从 true -> false 时写入一次 false，避免 ts_alarm 垃圾数据。
                if (lastState != null && lastState.alarmon)
                {
                    _dbContext.ts_alarm.Add(new ts_alarm
                    {
                        alarmid = alarm.AlarmId,
                        alarmon = false,
                        timestamp = now
                    });
                    await _dbContext.SaveChangesAsync(token).ConfigureAwait(false);
                }
            }
        }
    }

    private (bool CondMet, decimal CondValue, Dictionary<string, string> Template)? TryEvaluateAlarmCondition(Alarm alarm)
    {
        var source = alarm.AlarmSource;
        if (source == null) return null;

        var template = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["{AlarmSourceName}"] = source.AlarmSourceName ?? string.Empty,
            ["{AlarmSourceType}"] = source.AlarmSourceType.ToString(CultureInfo.InvariantCulture),
            ["{AlarmId}"] = alarm.AlarmId.ToString(CultureInfo.InvariantCulture),
            ["{AlarmType}"] = alarm.AlarmType.ToString(CultureInfo.InvariantCulture)
        };

        decimal actualValue;
        bool condMet;

        switch (source.AlarmSourceType)
        {
            case (int)Core.AlarmSourceType.Param: // Param
            {
                var setting = source.ParamAlarmSetting?.FirstOrDefault();
                if (setting == null) return null;

                if (!TryGetParamSettingRealtimeValue(setting.ParamSource, setting.ParamSourceId, setting.ParamId, out actualValue))
                    return null;

                var threshold = ParseDecimal(setting.Threshold, out var thresholdValue) ? thresholdValue : 0;
                condMet = Compare(actualValue, setting.CompareMethod, threshold);

                template["{ParamName}"] = setting.Param?.ParamName ?? string.Empty;
                template["{CompareMethod}"] = ((CompareMethod)setting.CompareMethod).ToString();
                template["{Threshold}"] = setting.Threshold ?? string.Empty;
                template["{AlarmValue}"] = actualValue.ToString(CultureInfo.InvariantCulture);

                break;
            }
            case (int)Core.AlarmSourceType.Andon: // Andon
            {
                var setting = source.AndonAlarmSetting?.FirstOrDefault();
                if (setting == null) return null;

                if (!TryGetParamSettingRealtimeValue(setting.ParamSource, setting.ParamSourceId, setting.ParamId, out actualValue))
                    return null;

                var threshold = ParseDecimal(setting.Threshold, out var thresholdValue) ? thresholdValue : 0;
                condMet = Compare(actualValue, setting.CompareMethod, threshold);

                template["{ParamName}"] = setting.Param?.ParamName ?? string.Empty;
                template["{AndonTypeName}"] = setting.AndonType?.AndonTypeName ?? string.Empty;
                template["{CompareMethod}"] = ((CompareMethod)setting.CompareMethod).ToString();
                template["{Threshold}"] = setting.Threshold ?? string.Empty;
                template["{AlarmValue}"] = actualValue.ToString(CultureInfo.InvariantCulture);

                break;
            }
            case (int)Core.AlarmSourceType.KPI: // KPI / Indicator (实现为：使用 Indicator.CalcExpression + 标签实时值计算)
            {
                var setting = source.IndicatorAlarmSetting?.FirstOrDefault();
                if (setting == null || setting.Indicator == null) return null;
                if (!TryEvaluateIndicatorRealtimeValue(setting, out actualValue))
                    return null;
                // 不包括等于：严格小于/大于触发
                condMet = actualValue < setting.DowntrendThreshold || actualValue > setting.UptrendThreshold;
                template["{IndicatorName}"] = setting.Indicator.IndicatorName ?? string.Empty;
                template["{DowntrendThreshold}"] = setting.DowntrendThreshold.ToString(CultureInfo.InvariantCulture);
                template["{UptrendThreshold}"] = setting.UptrendThreshold.ToString(CultureInfo.InvariantCulture);
                template["{AlarmValue}"] = actualValue.ToString(CultureInfo.InvariantCulture);
                break;
            }
            default:
                return null;
        }

        return (condMet, actualValue, template);
    }

    private bool TryEvaluateIndicatorRealtimeValue(IndicatorAlarmSetting setting, out decimal value)
    {
        value = 0;
        var expression = setting.Indicator?.CalcExpression;
        if (string.IsNullOrWhiteSpace(expression)) return false;

        var tagIndex = new Dictionary<string, TagDto>(StringComparer.OrdinalIgnoreCase);
        foreach (var tag in DataPool.Instance.NewestTagList)
        {
            if (tag == null) continue;
            if (string.IsNullOrEmpty(tag.TagName)) continue;
            // 优先取 Good 状态
            if (!tagIndex.TryGetValue(tag.TagName, out var existing) || (existing.Status != "Good" && tag.Status == "Good"))
                tagIndex[tag.TagName] = tag;
        }

        var expr = expression;
        foreach (Match m in PlaceholderRegex.Matches(expression))
        {
            var placeholder = m.Groups["name"].Value;
            if (!tagIndex.TryGetValue(placeholder, out var tag)) return false;
            if (tag.Status != "Good") return false;
            if (!ParseDecimal(tag.RealtimeValue, out var tagValue)) return false;

            expr = expr.Replace("{" + placeholder + "}", tagValue.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        var helper = new ExpressionHelper();
        var resultStr = helper.ExpresssionCalculate(expr);
        if (!ParseDecimal(resultStr, out value)) return false;
        return true;
    }

    private bool TryGetParamSettingRealtimeValue(int paramSource, int paramSourceId, int paramId, out decimal value)
    {
        value = 0;
        var tagId = ResolveParamTagId(paramSource, paramSourceId, paramId);
        if (tagId <= 0) return false;

        var tag = DataPool.Instance.NewestTagList.FirstOrDefault(t => t.TagId == tagId)
                  ?? DataPool.Instance.OriginalTagList.FirstOrDefault(t => t.TagId == tagId);
        if (tag == null) return false;
        if (tag.Status != "Good") return false;
        if (!ParseDecimal(tag.RealtimeValue, out value)) return false;
        return true;
    }

    private int ResolveParamTagId(int paramSource, int paramSourceId, int paramId)
    {
        if (_paramTagIdCache.TryGetValue((paramSource, paramSourceId, paramId), out var cached))
            return cached;

        int digitalEntityId = 0;
        if (paramSource == 1010) // Eq
        {
            digitalEntityId = _dbContext.Eq.AsNoTracking()
                .Where(x => x.EqId == paramSourceId)
                .Select(x => x.DigitalEntityId)
                .FirstOrDefault();
        }
        else if (paramSource == 1020) // Meter
        {
            digitalEntityId = _dbContext.Meter.AsNoTracking()
                .Where(x => x.MeterId == paramSourceId)
                .Select(x => x.DigitalEntityId)
                .FirstOrDefault();
        }

        if (digitalEntityId <= 0)
        {
            _paramTagIdCache.TryAdd((paramSource, paramSourceId, paramId), 0);
            return 0;
        }

        var item = _dbContext.DigitalEntityParamItem.AsNoTracking()
            .FirstOrDefault(m => m.DigitalEntityId == digitalEntityId && m.ParamId == paramId);

        var tagId = item?.TagId ?? 0;
        _paramTagIdCache.TryAdd((paramSource, paramSourceId, paramId), tagId);
        return tagId;
    }

    private static bool ParseDecimal(string? value, out decimal result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(value)) return false;
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result) ||
               decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out result);
    }

    private static bool Compare(decimal actual, int compareMethod, decimal threshold)
    {
        return ((CompareMethod)compareMethod) switch
        {
            CompareMethod.Equals => actual == threshold,
            CompareMethod.DoesNotEqual => actual != threshold,
            CompareMethod.IsGreaterThan => actual > threshold,
            CompareMethod.IsGreaterThanOrEqaulTo => actual >= threshold,
            CompareMethod.IsLessThan => actual < threshold,
            CompareMethod.IsLessThanOrEqaulTo => actual <= threshold,
            _ => false
        };
    }

    private async Task<bool> IsAlarmPolicyTriggeredAsync(int alarmId, AlarmPolicy policy, DateTime now, CancellationToken token)
    {
        // TriggerType: time limit / count limit
        var lastFalse = await _dbContext.ts_alarm.AsNoTracking()
            .Where(t => t.alarmid == alarmId && !t.alarmon)
            .OrderByDescending(t => t.timestamp)
            .Select(t => (DateTime?)t.timestamp)
            .FirstOrDefaultAsync(token)
            .ConfigureAwait(false);

        var since = lastFalse ?? DateTime.MinValue;

        var trueQuery = _dbContext.ts_alarm.AsNoTracking()
            .Where(t => t.alarmid == alarmId && t.alarmon && t.timestamp > since);

        var trueCount = await trueQuery.CountAsync(token).ConfigureAwait(false);
        if (trueCount <= 0) return false;

        // first true after last false
        var firstTrueTime = await trueQuery.OrderBy(t => t.timestamp).Select(t => (DateTime?)t.timestamp)
            .FirstOrDefaultAsync(token).ConfigureAwait(false);
        if (firstTrueTime == null) return false;

        if (policy.TriggerType == (int)TriggerType.TimeLimit)
        {
            var elapsedSeconds = (now - firstTrueTime.Value).TotalSeconds;
            return elapsedSeconds > policy.TriggerThreshold;
        }

        if (policy.TriggerType == (int)TriggerType.CountLimit)
        {
            return trueCount > policy.TriggerThreshold;
        }

        return false;
    }

    private void SendMessage(AlarmMsgHandler msgHandler, List<int> recipients, Alarm alarm, Dictionary<string, string> template, decimal alarmValue, AlarmPolicy? policy = null)
    {
        if (recipients == null || recipients.Count == 0) return;
        var senderUserId = recipients[0];

        var context = new Dictionary<string, string>(template, StringComparer.OrdinalIgnoreCase)
        {
            ["{PolicyTriggerThreshold}"] = policy?.TriggerThreshold.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
            ["{PolicyTriggerType}"] = policy == null ? string.Empty : ((TriggerType)policy.TriggerType).ToString()
        };

        string title = ReplacePlaceholders(msgHandler.MsgTitleFormat ?? string.Empty, context);
        string content = ReplacePlaceholders(msgHandler.MsgContentFormat ?? string.Empty, context);

        if (string.IsNullOrWhiteSpace(title))
            title = $"{alarm.AlarmSource?.AlarmSourceName} 报警";
        if (string.IsNullOrWhiteSpace(content))
            content = title;

        if (title.Length > 50) title = title[..50];
        if (content.Length > 500) content = content[..500];

        var msg = new Msg
        {
            MsgId = 0,
            MsgType = msgHandler.MsgType,
            MsgRsType = 0, // 现有系统未提供该字段的报警策略，此处使用默认值
            MsgGrade = msgHandler.MsgGrade,
            MsgBizTypeId = msgHandler.MsgBizTypeId,
            MsgTitle = title,
            MsgContent = content,
            SenderUserId = senderUserId,
            SenderDateTime = DateTime.UtcNow
        };

        using var tx = _dbContext.Database.BeginTransaction();
        _dbContext.Msg.Add(msg);
        _dbContext.SaveChanges();

        var receiveRecords = recipients
            .Distinct()
            .Select(uid => new MsgReceiveRecord
            {
                MsgReceiveRecordId = 0,
                MsgId = msg.MsgId,
                ReceiveUserId = uid,
                ReceiveDateTime = DateTime.UtcNow
            })
            .ToList();

        _dbContext.MsgReceiveRecord.AddRange(receiveRecords);
        _dbContext.SaveChanges();
        tx.Commit();
    }

    private void ExecuteIoWrite(int tagId, string? tagValue)
    {
        if (tagId <= 0) return;
        if (tagValue == null) tagValue = string.Empty;

        // 优先：通过 DataSupervisor 找到对应协议的 SouthboundInterface
        // 其次：直接把值回灌到 DataPool（内部 Tag），保证至少能触发后续计算/提交流程。
        var tag = _dbContext.Tag.AsNoTracking().FirstOrDefault(t => t.TagId == tagId);
        if (tag == null) return;

        var targetServer = _dataSupervisor.SbiServers.FirstOrDefault(s =>
            s.MonitoredTags != null && s.MonitoredTags.Any(mt => mt.TagId == tagId)) ??
                            _dataSupervisor.SbiServers.FirstOrDefault(s =>
                                s.MonitoredTags != null && s.MonitoredTags.Any(mt => mt.TagAddress == tag.TagAddress));

        // 构造最小 TagDto（sbi.Write 只依赖 TagAddress + RealtimeValue）
        var tagDto = new TagDto
        {
            TagId = tag.TagId,
            DeviceId = tag.DeviceId,
            TagType = tag.TagType,
            TagName = tag.TagName,
            TagTopic = tag.TagTopic,
            TagAddress = tag.TagAddress,
            CalcMethod = tag.CalcMethod,
            CalcExpression = tag.CalcExpression,
            RwType = tag.RwType,
            ValueType = tag.ValueType,
            DefaultValue = tag.DefaultValue,
            UploadMethod = tag.UploadMethod,
            Memo = tag.Memo,
            RealtimeValue = tagValue,
            Status = "Good",
            ChannelName = "",
            DeviceName = "",
            DeviceSn = "",
            TagFullName = tag.TagTopic ?? string.Empty,
            LastUpdateTime = DateTime.UtcNow
        };

        if (targetServer != null)
        {
            try
            {
                targetServer.Write(tagDto);
                return;
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"[AlarmSupervisor] IO write via southbound failed: {ex.Message}");
                // fallthrough
            }
        }

        // 回灌 DataPool：用于无 Southbound 直连、或 TagType 非 IO（例如 User）时的兜底。
        var existing = DataPool.Instance.NewestTagList.FirstOrDefault(t => t.TagId == tagId) ??
                        DataPool.Instance.OriginalTagList.FirstOrDefault(t => t.TagId == tagId);
        if (existing == null) return;

        var updated = existing.Clone() as TagDto;
        if (updated == null) return;
        updated.RealtimeValue = tagValue;
        updated.Status = "Good";
        updated.LastUpdateTime = DateTime.UtcNow;

        DataPool.Instance.BufferTagQueue.Enqueue(updated);
    }

    private static string ReplacePlaceholders(string template, Dictionary<string, string> context)
    {
        if (string.IsNullOrEmpty(template)) return string.Empty;
        var result = template;
        foreach (var kv in context)
        {
            result = result.Replace(kv.Key, kv.Value ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }
        return result;
    }
}
