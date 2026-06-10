using System.Threading;
using Newtonsoft.Json;
using Npgsql;
using Scutum.Core;

namespace Scutum.IIoT
{
    /// <summary>
    /// 数据提交器，用于将采集到的数据提交到数据库
    /// 包含Tag数据、报警数据、消息数据等的提交
    /// </summary>
    public class DataCommitter
    {
        private DateTime ZeroTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);

        /// <summary>串行化 Tag 批处理与 FlushPendingTagsBeforeClear，避免与后台提交并发双写。</summary>
        private readonly SemaphoreSlim _tagCommitGate = new(1, 1);

        // 后台任务
        private Task _Task = null;
        //private Task _CrossSectionTask = null;
        private static DataCommitter _Instance = null;

        private string _rdbmsConnectionString = string.Empty;

        public int PoolSize { get; set; }
        public int Interval { get; set; } = 1000;

        public bool IsRunning { get; set; }

        public static DataCommitter Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new DataCommitter();
                return _Instance;
            }
        }

        private DataCommitter()
        {
        }

        public void Configure(AppSettingArgs settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            _rdbmsConnectionString = settings.RdbmsConnectionString ?? string.Empty;
            PoolSize = settings.PoolSize <= 0 ? 300 : settings.PoolSize;
        }

        public void Startup()
        {
            //启动数据提交后台任务
            IsRunning = true;
            // 使用异步方式启动后台 Task（fire and forget 模式）
            _Task = Task.Run(async () => await DoWork());
            //_CrossSectionTask = Task.Run(async () => await CrossSectionWork());

            DataAcqLogger.Logger.Info("【DataCommitter】Start");
        }

        public void Shutdown()
        {
            IsRunning = false;
            try
            {
                if (_Task != null)
                    _Task.Wait(TimeSpan.FromSeconds(120));
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("【DataCommitter】Shutdown 等待后台任务: " + ex.Message);
            }
            DataAcqLogger.Logger.Info("【DataCommitter】Stop");
        }

        /// <summary>
        /// 在清空 DataPool 前尽力将待提交 Tag 写入库（与 CommitTagQueue 互斥）。
        /// </summary>
        public void FlushPendingTagsBeforeClear()
        {
            _tagCommitGate.Wait();
            try
            {
                DrainPendingTagBatchesSync();
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("【DataCommitter】FlushPendingTagsBeforeClear: " + ex.Message);
            }
            finally
            {
                _tagCommitGate.Release();
            }
        }

        private async Task DoWork()
        {
            while (IsRunning)
            {
                await Task.Delay(Interval);
                await CommitTagQueue();
            }
            while (!DataPool.Instance.PendingTagQueue.IsEmpty)
                await CommitTagQueue();
        }

        /// <summary>
        /// 提交Tag数据到数据库
        /// </summary>
        /// <returns></returns>
        private async Task CommitTagQueue()
        {
            await _tagCommitGate.WaitAsync().ConfigureAwait(false);
            try
            {
                DrainPendingTagBatchesSync();
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("【DataCommitter】Commit ODS_Original Exception:" + ex.Message);
            }
            finally
            {
                _tagCommitGate.Release();
            }
        }

        /// <summary>
        /// 按批出队并处理；不依赖 Count 作为循环条件（避免 ConcurrentQueue 计数的竞态）。
        /// </summary>
        private void DrainPendingTagBatchesSync()
        {
            int maxBatch = PoolSize > 0 ? PoolSize : 300;
            while (!DataPool.Instance.PendingTagQueue.IsEmpty)
            {
                var mTagsTemp = new List<Data.Dtos.TagDto>();
                for (int i = 0; i < maxBatch && DataPool.Instance.PendingTagQueue.TryDequeue(out var mTag); i++)
                    mTagsTemp.Add(mTag);
                if (mTagsTemp.Count == 0)
                    break;
                ProcessTagBatch(mTagsTemp);
            }
        }

        /// <summary>
        /// 处理一批已出队的 Tag：构建失败回灌整批；COPY 失败回灌可写行；监控更新失败仅记日志（数据已落库）。
        /// </summary>
        private void ProcessTagBatch(List<Data.Dtos.TagDto> mTagsTemp)
        {
            var ts_Tag_Origs = new List<Data.Models.ts_tag_orig>();
            var tagsForCopy = new List<Data.Dtos.TagDto>();
            try
            {
                foreach (var item in mTagsTemp)
                {
                    if (item != null && item.RealtimeValue != null && item.RealtimeValue != "")
                    {
                        tagsForCopy.Add(item);
                        ts_Tag_Origs.Add(new Data.Models.ts_tag_orig()
                        {
                            tagid = item.TagId,
                            tagvalue = item.RealtimeValue,
                            timestamp = item.LastUpdateTime
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("【DataCommitter】构建 ts_tag_orig 异常，回灌本批: " + ex.Message);
                RequeuePendingTags(FilterNonNullTags(mTagsTemp));
                return;
            }

            if (ts_Tag_Origs.Count == 0)
                return;

            if (string.IsNullOrWhiteSpace(_rdbmsConnectionString))
            {
                DataAcqLogger.Logger.Error("【DataCommitter】RdbmsConnectionString 未配置，将本批回灌待提交队列");
                RequeuePendingTags(tagsForCopy);
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(_rdbmsConnectionString))
                {
                    connection.Open();

                    using (var writer = connection.BeginBinaryImport("COPY ts_tag_orig (tagId, tagvalue, timestamp) FROM STDIN (FORMAT BINARY)"))
                    {
                        foreach (var item in ts_Tag_Origs)
                        {
                            writer.StartRow();
                            writer.Write(item.tagid);
                            writer.Write(item.tagvalue);
                            writer.Write(item.timestamp.ToUniversalTime());
                        }

                        writer.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : "";
                DataAcqLogger.Logger.Error("【DataCommitter】Commit ODS_Original COPY 失败，将本批回灌待提交队列: " + ex.Message + inner);
                RequeuePendingTags(tagsForCopy);
                return;
            }

            try
            {
                DataPool.Instance.DaqMonitor.LastCommitDateTime = DateTime.Now;
                DataPool.Instance.DaqMonitor.LastCommitTagCount = ts_Tag_Origs.Count;
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error("【DataCommitter】更新 DaqMonitor 异常（数据已写入）: " + ex.Message);
            }
        }

        private static List<Data.Dtos.TagDto> FilterNonNullTags(List<Data.Dtos.TagDto> tags)
        {
            var list = new List<Data.Dtos.TagDto>();
            if (tags == null)
                return list;
            foreach (var t in tags)
            {
                if (t != null)
                    list.Add(t);
            }
            return list;
        }

        /// <summary>
        /// COPY/连接失败时，将本批实际参与插入的 Tag 回灌到待提交队列，由后续周期重试。
        /// </summary>
        private static void RequeuePendingTags(List<Data.Dtos.TagDto> tags)
        {
            if (tags == null || tags.Count == 0)
                return;
            foreach (var t in tags)
            {
                if (t != null)
                    DataPool.Instance.PendingTagQueue.Enqueue(t);
            }
        }

        //private async Task CrossSectionWork()
        //{
        //    while (IsRunning)
        //    {
        //        await Task.Delay(Interval);
        //        await CommitParamCrossSectionQueue();
        //    }
        //}

        //提交参数截面数据到数据库
        //private async Task CommitParamCrossSectionQueue()
        //{
            //if (DataPool.Instance.PendingCrossSectionParamQueue.Count == 0)
            //    return;

            //try
            //{
            //    while (DataPool.Instance.PendingCrossSectionParamQueue.Count > 0)
            //    {
            //        int takecount = PoolSize;
            //        if (DataPool.Instance.PendingCrossSectionParamQueue.Count < PoolSize)
            //            takecount = DataPool.Instance.PendingCrossSectionParamQueue.Count;

            //        List<Data.Dtos.EqParamItemDto> mTagsTemp = new List<Data.Dtos.EqParamItemDto>();
            //        for (int i = 0; i < takecount; i++)
            //        {
            //            Data.Dtos.EqParamItemDto mTag = new Data.Dtos.EqParamItemDto();
            //            if (DataPool.Instance.PendingCrossSectionParamQueue.TryDequeue(out mTag))
            //            {
            //                mTagsTemp.Add(mTag);
            //            }
            //            else
            //            {
            //                break;
            //            }
            //        }

            //        //将数据转换为PostgreSql时序表的数据格式
            //        List<Data.Models.ts_eq_snap> ts_Tag_Benchmarks = new List<Data.Models.ts_eq_snap>();
            //        foreach (var item in mTagsTemp)
            //        {
            //            if (item.TagValue != null && item.TagValue != "")
            //            {
            //                var itemTarget = new Data.Models.ts_eq_snap()
            //                {
            //                    eqid = item.EqId,
            //                    tagid = item.TagId,
            //                    tagvalue = item.TagValue,
            //                    timestamp = item.LastUpdateTime
            //                };

            //                ts_Tag_Benchmarks.Add(itemTarget);
            //            }
            //        }

            //        if (ts_Tag_Benchmarks != null && ts_Tag_Benchmarks.Count > 0)
            //        {
            //            using (var connection = new NpgsqlConnection(_rdbmsConnectionString))
            //            {
            //                connection.Open();

            //                //deepseek建议：使用二进制COPY FROM STDIN (BINARY)方式批量插入数据，性能更高
            //                using (var writer = connection.BeginBinaryImport("COPY ts_tag_benchmark (tagId, tagvalue, timestamp, eqId) FROM STDIN (FORMAT BINARY)"))
            //                {
            //                    foreach (var item in ts_Tag_Benchmarks)
            //                    {
            //                        writer.StartRow();
            //                        writer.Write(item.tagid);
            //                        writer.Write(item.tagvalue);
            //                        writer.Write(item.timestamp.ToUniversalTime());
            //                        writer.Write(item.eqid);
            //                    }

            //                    writer.Complete();
            //                }
            //            }
            //        }

            //        //清空已处理的数据
            //        //for (int i = 0; i < takecount; i++)
            //        //{
            //        //    DataPool.Instance.PendingCrossSectionParamQueue.Dequeue();
            //        //}
            //    }
            //}
            //catch (Exception ex)
            //{
            //    DataAcqLogger.Logger.Error("【DataCommitter】Commit ODS_CrossSection Exception:" + ex.Message);
            //}
        //}

    }
}
