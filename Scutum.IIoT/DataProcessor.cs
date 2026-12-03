using System.Globalization;
using System.Text.RegularExpressions;
using NCalc.Handlers;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IIoT.Events;

namespace Scutum.IIoT
{
    /// <summary>
    /// 数据处理线程
    /// </summary>
    public class DataProcessor
    {
        private Task _Task = null;
        private int _Interval = 1000;
        private static DataProcessor _Instance = null;
        private ITagChangePublisher _tagChangePublisher;

        private volatile bool _isRunning;
        public bool IsRunning { get => _isRunning; set => _isRunning = value; }
        public int Interval { get => _Interval; set => _Interval = value; }

        // TagFullName -> TagDto 索引，避免在高频计算/更新里做 O(N) FirstOrDefault 扫描
        private Dictionary<string, TagDto> _tagByFullName = new(StringComparer.Ordinal);

        public static DataProcessor Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new DataProcessor();
                return _Instance;
            }
        }

        private DataProcessor()
        {
        }

        /// <summary>
        /// 由宿主注入 Tag 变更发布器；未配置时不发布。
        /// </summary>
        public void Configure(ITagChangePublisher publisher)
        {
            _tagChangePublisher = publisher;
        }

        public void Startup()
        {
            if (_Task == null || _Task.IsCompleted)
                _Task = new Task(DoWork);
            //构建Tag索引
            BuildTagIndex();
            IsRunning = true;
            _Task.Start();
            DataAcqLogger.Logger.Info("DataProcessor Start");
        }

        public void Shutdown()
        {
            IsRunning = false;
            try
            {
                if (_Task != null && !_Task.IsCompleted)
                    _Task.Wait(TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("DataProcessor Shutdown 等待后台任务异常: " + ex.Message);
            }

            DataAcqLogger.Logger.Info("DataProcessor Stop");
        }

        /// <summary>
        /// 1，先处理完Buffer，Buffer仅包含IO点及User点可以被主动变化，将变化更新到Newest
        /// 2，依据Newest执行Calculate计算点
        /// 3，统计点Statistics-Todo
        /// 4，最后执行System点-Todo
        /// </summary>
        private void DoWork()
        {
            while (IsRunning)
            {
                Thread.Sleep(Interval);
                try
                {
                    List<TagChangedEvent> changedEvents = null;
                    lock (DataPool.LockObject)
                    {
                        changedEvents = new List<TagChangedEvent>();
                        //处理完Buffer，将变化更新到Newest
                        while (DataPool.Instance.BufferTagQueue.TryDequeue(out var tagBuffer))
                        {
                            if (tagBuffer == null) continue;
                            _tagByFullName.TryGetValue(tagBuffer.TagFullName, out var tagNewest);
                            if (tagNewest == null) continue;
                            //非用户点与IO点不处理
                            if (tagNewest.TagType != (int)TagType.IO && tagNewest.TagType != (int)TagType.User) continue;
                            //处理变化上传情况,
                            if (tagNewest.UploadMethod == (int)Core.UploadMethod.OnChange)
                            {
                                if (tagNewest.RealtimeValue == null || tagNewest.RealtimeValue != tagBuffer.RealtimeValue)
                                {
                                    var oldValue = tagNewest.RealtimeValue;
                                    // IO 点状态为 Bad 时不刷新最后更新时间
                                    if (tagNewest.TagType == (int)TagType.IO
                                        && string.Equals(tagBuffer.Status, "Bad", StringComparison.OrdinalIgnoreCase))
                                        tagBuffer.LastUpdateTime = tagNewest.LastUpdateTime;
                                    //更新Newest
                                    tagNewest.RealtimeValue = tagBuffer.RealtimeValue;
                                    tagNewest.LastUpdateTime = tagBuffer.LastUpdateTime;
                                    tagNewest.Status = tagBuffer.Status;
                                    //提交入库队列
                                    TagDto tagObject_0 = tagBuffer.Clone() as TagDto;
                                    if (tagObject_0 != null)
                                        DataPool.Instance.PendingTagQueue.Enqueue(tagObject_0);
                                    changedEvents.Add(CreateChangedEvent(tagNewest, oldValue));
                                }
                            }
                            //不管是否变化，都需要上传
                            else
                            {
                                if (tagNewest.RealtimeValue != null)
                                {
                                    var oldValue = tagNewest.RealtimeValue;
                                    var valueChanged = oldValue != tagBuffer.RealtimeValue;
                                    // IO 点状态为 Bad 时不刷新最后更新时间
                                    if (tagNewest.TagType == (int)TagType.IO
                                        && string.Equals(tagBuffer.Status, "Bad", StringComparison.OrdinalIgnoreCase))
                                        tagBuffer.LastUpdateTime = tagNewest.LastUpdateTime;
                                    //更新Newest
                                    tagNewest.RealtimeValue = tagBuffer.RealtimeValue;
                                    tagNewest.LastUpdateTime = tagBuffer.LastUpdateTime;
                                    tagNewest.Status = tagBuffer.Status;
                                    //提交入库队列
                                    TagDto tagObject_1 = tagBuffer.Clone() as TagDto;
                                    if (tagObject_1 != null)
                                        DataPool.Instance.PendingTagQueue.Enqueue(tagObject_1);
                                    if (valueChanged)
                                        changedEvents.Add(CreateChangedEvent(tagNewest, oldValue));
                                }
                            }
                        }
                        //处理Newest的计算点
                        HandleCalcTag(changedEvents);
                    }

                    if (changedEvents != null && changedEvents.Count > 0)
                        _tagChangePublisher?.Publish(changedEvents);
                }
                catch (Exception ex)
                {
                    DataAcqLogger.Logger.Error("DataProcessor SaveLatestTag Exception:" + ex.Message);
                }
            }
        }

        private void HandleCalcTag(List<TagChangedEvent> changedEvents)
        {
            foreach (var tagNewest in DataPool.Instance.NewestTagList)
            {
                if (tagNewest != null && tagNewest.TagType != (int)TagType.Calculation) continue;
                var tagOldValue = tagNewest.RealtimeValue;
                var tagOldLastUpdateTime = tagNewest.LastUpdateTime;
                //计算Tag
                CalculateTag(tagNewest);
                var valueChanged = tagOldValue == null || tagOldValue != tagNewest.RealtimeValue;
                //变化上传处理
                if (tagNewest.UploadMethod == (int)Core.UploadMethod.OnChange)
                {
                    // 与 IO 点一致：仅值变化时更新 LastUpdateTime
                    if (!valueChanged)
                        tagNewest.LastUpdateTime = tagOldLastUpdateTime;
                    else
                    {
                        TagDto tagObject_0 = tagNewest.Clone() as TagDto;
                        if (tagObject_0 != null)
                            DataPool.Instance.PendingTagQueue.Enqueue(tagObject_0);
                        changedEvents.Add(CreateChangedEvent(tagNewest, tagOldValue));
                    }
                }
                else
                {
                    TagDto tagObject_1 = tagNewest.Clone() as TagDto;
                    if (tagObject_1 != null)
                        DataPool.Instance.PendingTagQueue.Enqueue(tagObject_1);
                    if (valueChanged)
                        changedEvents.Add(CreateChangedEvent(tagNewest, tagOldValue));
                }
            }
        }

        private static TagChangedEvent CreateChangedEvent(TagDto tag, string oldValue)
        {
            return new TagChangedEvent
            {
                TagId = tag.TagId,
                DeviceId = tag.DeviceId,
                TagFullName = tag.TagFullName ?? string.Empty,
                OldValue = oldValue,
                NewValue = tag.RealtimeValue,
                Status = tag.Status ?? string.Empty,
                Timestamp = tag.LastUpdateTime == default ? DateTime.Now : tag.LastUpdateTime
            };
        }

        private void CalculateTag(TagDto tagItem)
        {
            try
            {
                DateTime dtTimestamp = DateTime.Now;
                if (tagItem == null) return;

                // 表达式示例：
                // 1) [点.RealtimeValue]*0.1
                // 2) [A.RealtimeValue]*N+[B.RealtimeValue]
                // 3) if([A.RealtimeValue]==K||[B.RealtimeValue]==K,1,0) — NCalc 5.x 已内置 if 与 ||
                // 4) 字符串：若 RealtimeValue 非数字，按字符串参与比较，表达式中字面量用单引号，如 if([M.RealtimeValue]=='Run',1,0)
                // 5) 与当前时间差（秒）：LastUpdateTime 为 Unix 毫秒。
                //    可用 (nowMs() - [A.LastUpdateTime]) / 1000.0
                //    或简写 ageSeconds([A.LastUpdateTime]) 表示「当前时间 − 点上次更新时间」的秒数
                // 6) 路径可省略前缀，缺省继承当前计算点的 Channel/Device/TagTopic：
                //    [Tag] / [Device.Tag] / [Channel.Device.Tag] / [Channel.Device.Topic.Tag]
                //    末段为 RealtimeValue|LastUpdateTime|Status 时视为属性，否则默认 RealtimeValue
                //    状态按字符串比较，如 if([CycleCount.Status]=='Bad',3040,3010)
                // 7) 质量传播：仅读取 RealtimeValue 时，源点 Status 非 Good，或值为 null/空白，
                //    则本计算点标 Bad。读 .Status / .LastUpdateTime 不做质量门禁，
                //    以便 if([x.Status]=='Bad',…) / 超时判断 这类诊断表达式仍可求值。
                if (!string.IsNullOrEmpty(tagItem.CalcExpression))
                {
                    // 表达式是否错误
                    bool hasError = false;
                    // NCalc 参数名不适合直接使用路径，先做别名映射 → (FullTagName, PropertyName)
                    var placeholderMap = new Dictionary<string, (string FullTagName, string PropertyName)>(StringComparer.Ordinal);

                    // 解析 [路径] / [路径.属性]，路径段数 1~4
                    var pattern = @"\[\s*((?:[^\[\]\.\s]+\s*\.\s*)*[^\[\]\.\s]+)\s*\]";

                    int placeholderIndex = 0;
                    var fullVariableToPlaceholder = new Dictionary<string, string>(StringComparer.Ordinal);
                    string normalizedExpression = Regex.Replace(tagItem.CalcExpression, pattern, m =>
                    {
                        if (!m.Success || m.Groups.Count < 2) return m.Value;
                        var fullVariable = m.Groups[0].Value;
                        if (!fullVariableToPlaceholder.TryGetValue(fullVariable, out var existingPlaceholder))
                        {
                            existingPlaceholder = $"_p{placeholderIndex++}";
                            fullVariableToPlaceholder[fullVariable] = existingPlaceholder;
                            if (!TryResolveCalcVariable(m.Groups[1].Value, tagItem, out var fullTagName, out var propertyName))
                            {
                                // 解析失败时仍占位，求值时按错误处理
                                placeholderMap[existingPlaceholder] = (string.Empty, string.Empty);
                            }
                            else
                            {
                                placeholderMap[existingPlaceholder] = (fullTagName, propertyName);
                            }
                        }
                        return existingPlaceholder;
                    });

                    // 创建NCalc表达式
                    NCalc.Expression expr = new NCalc.Expression(normalizedExpression);
                    var evalAt = dtTimestamp;
                    expr.EvaluateFunction += (string name, FunctionEventArgs args) =>
                    {
                        if (string.Equals(name, "nowMs", StringComparison.OrdinalIgnoreCase) && args.Parameters.Count == 0)
                        {
                            // 与 GetTagPropertyValue(LastUpdateTime) 一致：本地时间 → Unix 毫秒；与本轮计算使用的 evalAt 对齐
                            args.Result = (double)new DateTimeOffset(evalAt).ToUnixTimeMilliseconds();
                            return;
                        }
                        if (string.Equals(name, "ageSeconds", StringComparison.OrdinalIgnoreCase) && args.Parameters.Count == 1)
                        {
                            var lastMs = Convert.ToDouble(args.Parameters.Evaluate(0));
                            var nowMs = (double)new DateTimeOffset(evalAt).ToUnixTimeMilliseconds();
                            args.Result = (nowMs - lastMs) / 1000.0;
                            return;
                        }
                    };
                    expr.EvaluateParameter += (string name, ParameterEventArgs args) =>
                    {
                        if (!placeholderMap.TryGetValue(name, out var variableInfo) ||
                            string.IsNullOrEmpty(variableInfo.FullTagName) ||
                            string.IsNullOrEmpty(variableInfo.PropertyName))
                        {
                            args.Result = 0;
                            hasError = true;
                            DataAcqLogger.Logger.Debug($"参数未映射或路径无效: {name}，表达式: {tagItem.CalcExpression}");
                            return;
                        }

                        string fullTagName = variableInfo.FullTagName;
                        string propertyName = variableInfo.PropertyName;

                        _tagByFullName.TryGetValue(fullTagName, out var realTag);
                        if (realTag == null)
                        {
                            hasError = true;
                            args.Result = 0;
                            DataAcqLogger.Logger.Debug(
                                $"计算点依赖未找到: calc={tagItem.TagFullName}, dep={fullTagName}, prop={propertyName}");
                            return;
                        }

                        // 仅 RealtimeValue 做质量传播；Status/LastUpdateTime 供诊断表达式使用
                        if (string.Equals(propertyName, "RealtimeValue", StringComparison.OrdinalIgnoreCase)
                            && !string.Equals(realTag.Status, "Good", StringComparison.OrdinalIgnoreCase))
                        {
                            hasError = true;
                            args.Result = 0;
                            var rv = realTag.RealtimeValue;
                            DataAcqLogger.Logger.Debug(
                                $"计算点依赖质量非 Good: calc={tagItem.TagFullName}, dep={fullTagName}, prop={propertyName}, " +
                                $"Status={realTag.Status ?? "null"}, RealtimeValue={(rv == null ? "null" : $"len={rv.Length}")}");
                            return;
                        }

                        // 获取属性值（数字可走算术；非数字字符串可走 NCalc 的字符串比较，如 [点.RealtimeValue]=='Run'）
                        object propertyValue = GetTagPropertyValue(realTag, propertyName, out var paramError);
                        if (paramError)
                        {
                            hasError = true;
                            args.Result = 0;
                            var rv = realTag.RealtimeValue;
                            DataAcqLogger.Logger.Debug(
                                $"计算点依赖取值失败: calc={tagItem.TagFullName}, dep={fullTagName}, prop={propertyName}, " +
                                $"Status={realTag.Status ?? "null"}, RealtimeValue={(rv == null ? "null" : (rv.Length == 0 ? "empty" : $"len={rv.Length}"))}");
                            return;
                        }

                        if (propertyValue is double d)
                            args.Result = d;
                        else if (propertyValue is float f)
                            args.Result = f;
                        else if (propertyValue is int i)
                            args.Result = i;
                        else if (propertyValue is long l)
                            args.Result = l;
                        else if (propertyValue is string str)
                            args.Result = str;
                        else
                            args.Result = propertyValue;
                    };

                    //计算结果
                    try
                    {
                        var calcResult = expr.Evaluate();
                        if (calcResult != null)
                        {
                            tagItem.RealtimeValue = calcResult.ToString();
                            tagItem.Status = "Good";
                            tagItem.LastUpdateTime = dtTimestamp;
                        }
                        else
                            hasError = true;

                    }
                    catch
                    {
                        hasError = true;
                    }

                    if (hasError)
                    {
                        tagItem.Status = "Bad";
                        tagItem.RealtimeValue = string.IsNullOrWhiteSpace(tagItem.DefaultValue) ? "" : tagItem.DefaultValue;
                        tagItem.LastUpdateTime = dtTimestamp;
                    }
                }
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Info("DataProcessor CalculateTag Fail:" + tagItem.TagFullName +
                                          ",Expression:" + tagItem.CalcExpression + "," + "Message:" + ex.Message);
            }
        }

        /// <summary>
        /// 解析计算表达式中的路径：末段若为已知属性则拆出；路径缺省段继承当前计算点。
        /// </summary>
        private static bool TryResolveCalcVariable(string inner, TagDto calcTag, out string fullTagName, out string propertyName)
        {
            fullTagName = string.Empty;
            propertyName = "RealtimeValue";

            if (string.IsNullOrWhiteSpace(inner) || calcTag == null)
                return false;

            var parts = inner.Split('.', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return false;

            if (IsKnownTagProperty(parts[^1]))
            {
                propertyName = parts[^1];
                parts = parts[..^1];
            }

            if (parts.Length is < 1 or > 4)
                return false;

            string channel;
            string device;
            string? topic;
            string tagName;

            switch (parts.Length)
            {
                case 1:
                    channel = calcTag.ChannelName;
                    device = calcTag.DeviceName;
                    topic = calcTag.TagTopic;
                    tagName = parts[0];
                    break;
                case 2:
                    channel = calcTag.ChannelName;
                    device = parts[0];
                    topic = calcTag.TagTopic;
                    tagName = parts[1];
                    break;
                case 3:
                    channel = parts[0];
                    device = parts[1];
                    topic = null;
                    tagName = parts[2];
                    break;
                default: // 4
                    channel = parts[0];
                    device = parts[1];
                    topic = parts[2];
                    tagName = parts[3];
                    break;
            }

            if (string.IsNullOrEmpty(channel) || string.IsNullOrEmpty(device) || string.IsNullOrEmpty(tagName))
                return false;

            fullTagName = string.IsNullOrEmpty(topic)
                ? $"{channel}.{device}.{tagName}"
                : $"{channel}.{device}.{topic}.{tagName}";
            return true;
        }

        private static bool IsKnownTagProperty(string name)
        {
            return string.Equals(name, "RealtimeValue", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(name, "LastUpdateTime", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(name, "Status", StringComparison.OrdinalIgnoreCase);
        }

        // 统一的获取属性值方法
        private object GetTagPropertyValue(TagDto tag, string propertyName, out bool hasError)
        {
            hasError = false;

            if (tag == null)
            {
                hasError = true;
                return 0;
            }

            try
            {
                switch (propertyName.ToLower())
                {
                    case "realtimevalue":
                        var realtime = tag.RealtimeValue;
                        // null 或空白均视为无效值，驱动计算点 Bad
                        if (string.IsNullOrWhiteSpace(realtime))
                        {
                            hasError = true;
                            return 0;
                        }
                        var raw = realtime.Trim();
                        // 字符型：始终按字符串交给 NCalc（如 'AAA'、'123' 均不转为数字）
                        if (tag.ValueType == (int)Scutum.Core.ValueType.String)
                        {
                            return raw;
                        }
                        // 非字符型：能解析为数字时按数值参与运算/与数字比较
                        if (double.TryParse(
                                raw,
                                NumberStyles.Float | NumberStyles.AllowThousands,
                                CultureInfo.InvariantCulture,
                                out var realtimeVal))
                        {
                            return realtimeVal;
                        }
                        // 无类型标记或数据异常时仍回退为字符串，便于 if([X.RealtimeValue]=='Run',1,0)
                        return raw;
                    case "lastupdatetime":
                        // NCalc 计算统一使用数值，时间按 Unix 毫秒时间戳参与运算
                        if (tag.LastUpdateTime == default)
                        {
                            hasError = true;
                            return 0;
                        }
                        return new DateTimeOffset(tag.LastUpdateTime).ToUnixTimeMilliseconds();
                    case "status":
                        // 状态始终按字符串参与比较，如 if([CycleCount.Status]=='Bad',3040,3010)
                        if (tag.Status == null)
                        {
                            hasError = true;
                            return 0;
                        }
                        return tag.Status.Trim();
                    default:
                        hasError = true;
                        return 0;
                }
            }
            catch
            {
                hasError = true;
                return 0;
            }
        }

        private void BuildTagIndex()
        {
            // 只有在 DataSupervisor 初始化/重建完成后才会调用 Startup，所以此处直接基于当前 NewestTagList 构建即可
            var dict = new Dictionary<string, TagDto>(StringComparer.Ordinal);
            foreach (var tag in DataPool.Instance.NewestTagList)
            {
                if (tag == null) continue;
                if (string.IsNullOrEmpty(tag.TagFullName)) continue;
                dict[tag.TagFullName] = tag;
            }
            _tagByFullName = dict;
        }
    }
}
