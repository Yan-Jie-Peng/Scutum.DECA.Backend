using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IIoT.Helpers;

namespace Scutum.IIoT
{
    /// <summary>
    /// MQTT 设备业务处理器：消费 PendingMqttBusinessQueue，处理工单查询/启动/关闭。
    /// </summary>
    public class MqttBusinessProcessor
    {
        private const int MaxRetryCount = 3;
        private const int SystemUserId = 1;

        private static MqttBusinessProcessor? _instance;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _eqGates = new(StringComparer.OrdinalIgnoreCase);
        private readonly SemaphoreSlim _processGate = new(1, 1);

        private IDbContextFactory<ScutumContext>? _dbContextFactory;
        private Task? _task;
        private volatile bool _isRunning;

        public int Interval { get; set; } = 200;
        public bool IsRunning => _isRunning;

        private const string LogPrefix = "[MqttBusinessProcessor]";

        public static MqttBusinessProcessor Instance => _instance ??= new MqttBusinessProcessor();

        private MqttBusinessProcessor()
        {
        }

        public void Configure(IDbContextFactory<ScutumContext> dbContextFactory, IConfiguration configuration)
        {
            _dbContextFactory = dbContextFactory ?? throw new ArgumentNullException(nameof(dbContextFactory));
            _ = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void Startup()
        {
            if (_dbContextFactory == null)
                throw new InvalidOperationException("MqttBusinessProcessor 未 Configure");

            if (_task != null && !_task.IsCompleted)
                return;

            _isRunning = true;
            _task = Task.Run(DoWorkAsync);
            DataAcqLogger.Logger.Info($"{LogPrefix} Start");
        }

        public void Shutdown()
        {
            _isRunning = false;
            try
            {
                if (_task != null)
                    _task.Wait(TimeSpan.FromSeconds(60));
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} Shutdown 等待后台任务: {ex.Message}");
            }

            DataAcqLogger.Logger.Info($"{LogPrefix} Stop");
        }

        /// <summary>
        /// 在清空 DataPool 前尽力处理队列中的业务消息。
        /// </summary>
        public void FlushPendingMessagesBeforeClear()
        {
            DrainQueueSync(processAll: true);
        }

        private async Task DoWorkAsync()
        {
            while (_isRunning)
            {
                await Task.Delay(Interval).ConfigureAwait(false);
                DrainQueueSync(processAll: false);
            }

            DrainQueueSync(processAll: true);
        }

        private void DrainQueueSync(bool processAll)
        {
            _processGate.Wait();
            try
            {
                do
                {
                    if (!DataPool.Instance.PendingMqttBusinessQueue.TryDequeue(out var message))
                        break;

                    var shouldRequeue = ProcessMessageSync(message);
                    if (shouldRequeue)
                        RequeueMessage(message);
                } while (processAll && !DataPool.Instance.PendingMqttBusinessQueue.IsEmpty);
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} 处理队列异常: {ex.Message}");
            }
            finally
            {
                _processGate.Release();
            }
        }

        private bool ProcessMessageSync(MqttBusinessMessage message)
        {
            var gate = _eqGates.GetOrAdd(message.EqCode, _ => new SemaphoreSlim(1, 1));
            gate.Wait();
            try
            {
                return message.BusinessType switch
                {
                    MqttBusinessType.GetOrder => !PublishWorkOrder(message.EqCode),
                    MqttBusinessType.StartWorkOrder => !StartWorkOrder(message.EqCode),
                    MqttBusinessType.CloseWorkOrder => !CloseWorkOrder(message.EqCode),
                    _ => false
                };
            }
            catch (Exception ex)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} 处理消息异常, eqCode={message.EqCode}, type={message.BusinessType}", ex);
                return true;
            }
            finally
            {
                gate.Release();
            }
        }

        private static void RequeueMessage(MqttBusinessMessage message)
        {
            message.RetryCount++;
            if (message.RetryCount > MaxRetryCount)
            {
                DataAcqLogger.Logger.Error(
                    $"{LogPrefix} 消息重试超限, eqCode={message.EqCode}, type={message.BusinessType}, retry={message.RetryCount}");
                return;
            }

            DataPool.Instance.PendingMqttBusinessQueue.Enqueue(message);
        }

        private bool PublishWorkOrder(string eqCode)
        {
            using var db = _dbContextFactory!.CreateDbContext();
            var activeStatus = RcdStatus.Active.ToInt32();
            var scheduledStatus = WorkOrderStatus.Scheduled.ToInt32();
            var inProcessStatus = WorkOrderStatus.InProcess.ToInt32();
            var suspendedStatus = WorkOrderStatus.Suspended.ToInt32();

            var orderInfo = (
                from eq in db.Eq.AsNoTracking()
                where eq.EqCode == eqCode
                join eua in db.EqUnitAsgmt.AsNoTracking() on eq.EqId equals eua.EqId
                where eua.IsHost
                join wu in db.WorkUnit.AsNoTracking() on eua.WorkUnitId equals wu.WorkUnitId
                join woca in db.WorkOrderCenterAsgmt.AsNoTracking() on wu.WorkCenterId equals woca.WorkCenterId
                where woca.RcdStatus == activeStatus
                join wo in db.WorkOrder.AsNoTracking().Include(m => m.MfgOrder) on woca.WorkOrderId equals wo.WorkOrderId
                where wo.WorkOrderStatus == scheduledStatus || wo.WorkOrderStatus == inProcessStatus || wo.WorkOrderStatus == suspendedStatus
                join inv in db.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                from inv in invGrp.DefaultIfEmpty()
                orderby wo.PlanStartAt
                select new MqttPublishOrderDto
                {
                    GetOrder = new List<bool> { false },
                    InventoryCode = new List<string> { inv != null ? inv.InventoryCode : string.Empty },
                    ProductName = new List<string> { inv != null ? inv.InventoryName : string.Empty },
                    PlanQty = new List<decimal> { wo.Qty },
                    DtStart = new List<string> { wo.PlanStartAt.ToString("yyyy-MM-dd HH:mm:ss") },
                    DtEnd = new List<string> { wo.PlanEndAt.ToString("yyyy-MM-dd HH:mm:ss") },
                    WorkOrderNo = new List<string> { wo.WorkOrderNo },
                    ERPWorkOrderNo = new List<string> { wo.MfgOrder.MfgOrderNo },
                    ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                }).FirstOrDefault();

            orderInfo ??= new MqttPublishOrderDto
            {
                WorkOrderNo = new List<string> { "Not Found Order" }
            };

            var mqttServer = DataPool.Instance.MqttServer;
            if (mqttServer == null || mqttServer.CurrentState != ServiceState.Running)
            {
                DataAcqLogger.Logger.Info($"{LogPrefix} GetOrder MqttServer 未就绪, eqCode={eqCode}");
                return false;
            }

            var topic = $"DECA/{eqCode}/Subscribe/GetOrder";
            var json = JsonSerializer.Serialize(orderInfo);
            mqttServer.PublishAsync(topic, json).GetAwaiter().GetResult();
            DataAcqLogger.Logger.Info($"{LogPrefix} GetOrder 已推送工单 {orderInfo.WorkOrderNo}, eqCode={eqCode}");
            return true;
        }

        private bool StartWorkOrder(string eqCode)
        {
            var scheduledStatus = WorkOrderStatus.Scheduled.ToInt32();
            var inProcessStatus = WorkOrderStatus.InProcess.ToInt32();

            using var db = _dbContextFactory!.CreateDbContext();
            var workOrder = FindWorkOrderByEqCode(db, eqCode, scheduledStatus);
            if (workOrder == null)
            {
                var inProcessOrder = FindWorkOrderByEqCode(db, eqCode, inProcessStatus);
                if (inProcessOrder != null)
                {
                    DataAcqLogger.Logger.Info($"{LogPrefix} StartOrder 工单已在进行中, eqCode={eqCode}, workOrderNo={inProcessOrder.WorkOrderNo}");
                    return true;
                }

                DataAcqLogger.Logger.Info($"{LogPrefix} StartOrder 未找到可启动工单, eqCode={eqCode}");
                return true;
            }

            var validationError = ValidateWorkOrderCenterForRun(db, workOrder.WorkOrderId);
            if (validationError != null)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} StartOrder {validationError}, eqCode={eqCode}");
                return true;
            }

            var mfgOrder = db.MfgOrder.Find(workOrder.MfgOrderId);
            if (mfgOrder == null)
            {
                DataAcqLogger.Logger.Error($"{LogPrefix} StartOrder 关联制造订单不存在, eqCode={eqCode}, workOrderNo={workOrder.WorkOrderNo}");
                return true;
            }

            if (mfgOrder.MfgOrderStatus != MfgOrderStatus.InProcess.ToInt32())
            {
                if (mfgOrder.MfgOrderStatus == MfgOrderStatus.Closed.ToInt32() ||
                    mfgOrder.MfgOrderStatus == MfgOrderStatus.Completed.ToInt32() ||
                    mfgOrder.MfgOrderStatus == MfgOrderStatus.Stocked.ToInt32())
                {
                    DataAcqLogger.Logger.Error($"{LogPrefix} StartOrder 制造订单已结束, eqCode={eqCode}, mfgOrderNo={mfgOrder.MfgOrderNo}");
                    return true;
                }
            }

            using var tx = db.Database.BeginTransaction();
            ApplyWorkOrderOp(db, workOrder, WorkOrderOpType.Start, SystemUserId, "MQTT设备启动");

            if (mfgOrder.MfgOrderStatus != MfgOrderStatus.InProcess.ToInt32())
                mfgOrder.MfgOrderStatus = MfgOrderStatus.InProcess.ToInt32();

            db.SaveChanges();
            tx.Commit();
            DataAcqLogger.Logger.Info($"{LogPrefix} StartOrder 工单已启动, eqCode={eqCode}, workOrderNo={workOrder.WorkOrderNo}");
            return true;
        }

        private bool CloseWorkOrder(string eqCode)
        {
            var closedStatus = WorkOrderStatus.Closed.ToInt32();
            var inProcessStatus = WorkOrderStatus.InProcess.ToInt32();
            var scheduledStatus = WorkOrderStatus.Scheduled.ToInt32();
            var suspendedStatus = WorkOrderStatus.Suspended.ToInt32();

            using var db = _dbContextFactory!.CreateDbContext();
            var workOrder = FindWorkOrderByEqCode(db, eqCode, inProcessStatus)
                ?? FindWorkOrderByEqCode(db, eqCode, scheduledStatus, suspendedStatus);
            if (workOrder == null)
            {
                DataAcqLogger.Logger.Info($"{LogPrefix} CloseOrder 未找到可关闭工单, eqCode={eqCode}");
                return true;
            }

            if (workOrder.WorkOrderStatus == closedStatus)
            {
                DataAcqLogger.Logger.Info($"{LogPrefix} CloseOrder 工单已关闭, eqCode={eqCode}, workOrderNo={workOrder.WorkOrderNo}");
                return true;
            }

            using var tx = db.Database.BeginTransaction();
            //workOrder.ClosedBy = SystemUserId;
            //workOrder.ClosedAt = DateTime.Now;
            ApplyWorkOrderOp(db, workOrder, WorkOrderOpType.Complete, SystemUserId, "MQTT设备关闭");
            db.SaveChanges();
            tx.Commit();
            DataAcqLogger.Logger.Info($"{LogPrefix} CloseOrder 工单已关闭, eqCode={eqCode}, workOrderNo={workOrder.WorkOrderNo}");
            return true;
        }

        private static WorkOrder? FindWorkOrderByEqCode(ScutumContext db, string eqCode, params int[] statuses)
        {
            var activeStatus = RcdStatus.Active.ToInt32();
            var statusSet = statuses.ToHashSet();

            return (
                from eq in db.Eq
                where eq.EqCode == eqCode
                join eua in db.EqUnitAsgmt on eq.EqId equals eua.EqId
                where eua.IsHost
                join wu in db.WorkUnit on eua.WorkUnitId equals wu.WorkUnitId
                join woca in db.WorkOrderCenterAsgmt on wu.WorkCenterId equals woca.WorkCenterId
                where woca.RcdStatus == activeStatus
                join wo in db.WorkOrder on woca.WorkOrderId equals wo.WorkOrderId
                where statusSet.Contains(wo.WorkOrderStatus)
                orderby wo.PlanStartAt
                select wo).FirstOrDefault();
        }

        private static string? ValidateWorkOrderCenterForRun(ScutumContext db, int workOrderId)
        {
            var activeStatus = RcdStatus.Active.ToInt32();
            var inProcessStatus = WorkOrderStatus.InProcess.ToInt32();
            var suspendedStatus = WorkOrderStatus.Suspended.ToInt32();

            var asgmt = db.WorkOrderCenterAsgmt
                .Include(m => m.WorkCenter)
                .Where(m => m.WorkOrderId == workOrderId)
                .OrderByDescending(m => m.RcdTimestamp)
                .FirstOrDefault();
            if (asgmt == null || asgmt.RcdStatus != activeStatus)
                return "未指定生产中心，无法操作";

            if (db.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == inProcessStatus))
            {
                var wo = db.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == inProcessStatus);
                return $"【{asgmt.WorkCenter.WorkCenterName}】正在执行工单【{wo.WorkOrder.WorkOrderNo}】";
            }

            if (db.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == suspendedStatus && m.RcdStatus == activeStatus))
            {
                var wo = db.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == suspendedStatus && m.RcdStatus == activeStatus);
                return $"【{asgmt.WorkCenter.WorkCenterName}】被工单【{wo.WorkOrder.WorkOrderNo}】占用";
            }

            return null;
        }

        private static void ApplyWorkOrderOp(ScutumContext db, WorkOrder order, WorkOrderOpType opType, int userId, string memo = "")
        {
            order.WorkOrderStatus = opType switch
            {
                WorkOrderOpType.Start => WorkOrderStatus.InProcess.ToInt32(),
                WorkOrderOpType.Resume => WorkOrderStatus.InProcess.ToInt32(),
                WorkOrderOpType.Suspend => WorkOrderStatus.Suspended.ToInt32(),
                WorkOrderOpType.Close => WorkOrderStatus.Closed.ToInt32(),
                WorkOrderOpType.Complete => WorkOrderStatus.Completed.ToInt32(),
                _ => throw new InvalidOperationException($"不支持的工单操作类型：{opType}")
            };

            db.WorkOrderOpRcd.Add(new WorkOrderOpRcd
            {
                WorkOrderId = order.WorkOrderId,
                OpType = opType.ToInt32(),
                OpUserId = userId,
                OpDateTime = DateTime.Now,
                Memo = memo ?? "",
            });
        }
    }
}
