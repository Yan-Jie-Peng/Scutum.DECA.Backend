using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Erp;
using Scutum.Erp.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class OrderMgmtService : IOrderMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly IDigiwinGatewayClient _Erp;
        private readonly DigiwinTiptopOptions _ErpOptions;

        public OrderMgmtService(
            ScutumContext context,
            IHttpContextAccessor httpContext,
            IDigiwinGatewayClient erp,
            DigiwinTiptopOptions erpOptions)
        {
            _DbContext = context;
            _HttpContext = httpContext;
            _Erp = erp;
            _ErpOptions = erpOptions;
        }

        public List<Core.EnumEntry<Core.WorkOrderType, int>> GetWorkOrderTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.WorkOrderType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.ErpOrderStatus, int>> GetErpOrderStatusList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ErpOrderStatus, int>();
            }
            catch
            {
                throw;
            }
        }

        #region MfgOrderType

        public void CreateMfgOrderType(MfgOrderTypeDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new MfgOrderType()
                    {
                        MfgOrderTypeId = 0,
                        MfgOrderTypeCode = entity.MfgOrderTypeCode,
                        MfgOrderTypeName = entity.MfgOrderTypeName,
                        Memo = entity.Memo,
                    };

                    _DbContext.MfgOrderType.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateMfgOrderType(MfgOrderTypeDto entity)
        {
            try
            {
                var model = _DbContext.MfgOrderType
                    .FirstOrDefault(a => a.MfgOrderTypeId == entity.MfgOrderTypeId);
                if (model == null)
                    throw new BusinessException($"��ǰ��������������");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderTypeCode = entity.MfgOrderTypeCode;
                    model.MfgOrderTypeName = entity.MfgOrderTypeName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteMfgOrderTypeByID(int id)
        {
            try
            {
                var model = _DbContext.MfgOrderType.Find(id);
                if (model == null)
                    throw new BusinessException($"��ǰ��������������");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.MfgOrderType.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public MfgOrderTypeDto GetMfgOrderTypeByID(int id)
        {
            try
            {
                var query = from a in _DbContext.MfgOrderType.AsNoTracking()
                            where a.MfgOrderTypeId == id
                            select new MfgOrderTypeDto
                            {
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                MfgOrderTypeCode = a.MfgOrderTypeCode,
                                MfgOrderTypeName = a.MfgOrderTypeName,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"��ѯ����������������");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<MfgOrderTypeDto> GetMfgOrderTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MfgOrderType.AsNoTracking()
                            select new MfgOrderTypeDto
                            {
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                MfgOrderTypeCode = a.MfgOrderTypeCode,
                                MfgOrderTypeName = a.MfgOrderTypeName,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region MfgOrder

        private void EnsureMfgOrderAreaValid(int areaId)
        {
            if (areaId <= 0 || !_DbContext.Area.Any(a => a.AreaId == areaId))
                throw new BusinessException("请指定有效的生产区域");
        }

        public void CreateMfgOrder(MfgOrderDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.MfgOrder.Any(m => m.MfgOrderNo == entity.MfgOrderNo))
                        throw new BusinessException("生产订单编码不能重复！");
                    if (entity.CreatedBy <= 0)
                        throw new BusinessException("创建人不能为空");
                    EnsureMfgOrderAreaValid(entity.AreaId);

                    //生产订单
                    var model = new MfgOrder()
                    {
                        MfgOrderId = 0,
                        MfgOrderTypeId = entity.MfgOrderTypeId,
                        SiteId = entity.SiteId,
                        AreaId = entity.AreaId,
                        DeptId = entity.DeptId,
                        ProdOrderNo = entity.ProdOrderNo,
                        MfgOrderNo = entity.MfgOrderNo,
                        MfgOrderStatus = MfgOrderStatus.Created.ToInt32(),
                        ErpStatus = 0,
                        MfgOrderDate = entity.MfgOrderDate,
                        ProductId = entity.ProductId,
                        Qty = entity.Qty,
                        PlanStartAt = entity.PlanStartAt,
                        PlanEndAt = entity.PlanEndAt,
                        Memo = entity.Memo ?? "",
                        CreatedBy = entity.CreatedBy,
                        CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                    };
                    _DbContext.MfgOrder.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateMfgOrder(MfgOrderDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //生产订单存在性检查
                    var model = _DbContext.MfgOrder
                        .FirstOrDefault(a => a.MfgOrderId == entity.MfgOrderId);
                    if (model == null)
                        throw new BusinessException($"当前生产订单不存在");

                    EnsureMfgOrderAreaValid(entity.AreaId);

                    if (model.MfgOrderStatus != (int)MfgOrderStatus.Created)

                        //代码重复检查
                        if (_DbContext.MfgOrder.Any(m => m.MfgOrderNo == entity.MfgOrderNo && m.MfgOrderId != entity.MfgOrderId))
                            throw new BusinessException("生产订单编码不能重复！");

                    model.MfgOrderTypeId = entity.MfgOrderTypeId;
                    model.SiteId = entity.SiteId;
                    model.AreaId = entity.AreaId;
                    model.DeptId = entity.DeptId;
                    model.ProdOrderNo = entity.ProdOrderNo;
                    model.MfgOrderNo = entity.MfgOrderNo;
                    model.MfgOrderDate = entity.MfgOrderDate;
                    model.MfgOrderDate = entity.MfgOrderDate;
                    model.ProductId = entity.ProductId;
                    model.Qty = entity.Qty;
                    model.PlanStartAt = entity.PlanStartAt;
                    model.PlanEndAt = entity.PlanEndAt;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 审核生产订单
        /// </summary>
        /// <param name="id"></param>
        public void Check(int id, int opUserId)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可审核
                if (model.MfgOrderStatus != MfgOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可审核");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32();
                    model.ReviewedBy = opUserId;
                    model.ReviewedAt = DateTime.Now;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 撤审生产订单
        /// </summary>
        /// <param name="id"></param>
        public void UnCheck(int id, int opUserId)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非审核状态不可撤审
                if (model.MfgOrderStatus != MfgOrderStatus.Scheduled.ToInt32())
                    throw new BusinessException($"当前生产订单不是审核状态，不可撤审");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderStatus = MfgOrderStatus.Created.ToInt32();
                    model.ReviewedBy = null;
                    model.ReviewedAt = null;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteMfgOrderByID(int id)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可删除
                if (model.MfgOrderStatus != MfgOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可删除");

                if (_DbContext.WorkOrder.Any(m => m.MfgOrderId == id))
                    throw new BusinessException($"当前生产订单已有排产工单，不可删除");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.MfgOrder.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public MfgOrderDto GetMfgOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.MfgOrder.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                            join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                            join dep in _DbContext.Department.AsNoTracking() on a.DeptId equals dep.DeptId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            join clo in _DbContext.User.AsNoTracking() on a.ClosedBy equals clo.UserId into cloGrp
                            from clo in cloGrp.DefaultIfEmpty()
                            where a.MfgOrderId == id
                            select new MfgOrderDto
                            {
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                SiteId = a.SiteId,
                                SiteCode = c.SiteCode,
                                SiteName = c.SiteName,
                                DeptId = a.DeptId,
                                DeptCode = dep.DeptCode,
                                DeptName = dep.DeptName,
                                AreaId = a.AreaId,
                                AreaCode = e.AreaCode,
                                AreaName = e.AreaName,
                                MfgOrderTypeCode = d.MfgOrderTypeCode,
                                MfgOrderTypeName = d.MfgOrderTypeName,
                                ProdOrderNo = a.ProdOrderNo,
                                MfgOrderNo = a.MfgOrderNo,
                                MfgOrderDate = a.MfgOrderDate,
                                MfgOrderStatus = a.MfgOrderStatus,
                                ErpStatus = a.ErpStatus,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                Qty = a.Qty,
                                PlanStartAt = a.PlanStartAt,
                                PlanEndAt = a.PlanEndAt,
                                Memo = a.Memo,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                ClosedBy = a.ClosedBy,
                                ClosedByName = clo != null ? clo.UserName : "",
                                ClosedAt = a.ClosedAt,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"查询的生产订单不存在");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<MfgOrderDto> GetMfgOrderList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MfgOrder.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                            join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                            join dep in _DbContext.Department.AsNoTracking() on a.DeptId equals dep.DeptId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId
                            join f in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals f.UnitId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            join clo in _DbContext.User.AsNoTracking() on a.ClosedBy equals clo.UserId into cloGrp
                            from clo in cloGrp.DefaultIfEmpty()
                            select new MfgOrderDto
                            {
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                SiteId = a.SiteId,
                                SiteCode = c.SiteCode,
                                SiteName = c.SiteName,
                                DeptId = a.DeptId,
                                DeptCode = dep.DeptCode,
                                DeptName = dep.DeptName,
                                AreaId = a.AreaId,
                                AreaCode = e.AreaCode,
                                AreaName = e.AreaName,
                                MfgOrderTypeCode = d.MfgOrderTypeCode,
                                MfgOrderTypeName = d.MfgOrderTypeName,
                                ProdOrderNo = a.ProdOrderNo,
                                MfgOrderNo = a.MfgOrderNo,
                                MfgOrderDate = a.MfgOrderDate,
                                MfgOrderStatus = a.MfgOrderStatus,
                                ErpStatus = a.ErpStatus,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                ProductModelNo = b.InventoryModelNo,
                                ProductUnitName = f.UnitName,
                                Qty = a.Qty,
                                PlanStartAt = a.PlanStartAt,
                                PlanEndAt = a.PlanEndAt,
                                Memo = a.Memo,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                ClosedBy = a.ClosedBy,
                                ClosedByName = clo != null ? clo.UserName : "",
                                ClosedAt = a.ClosedAt,
                                CpltQty = _DbContext.ProdCpltOrder.Where(m => m.MfgOrderId == a.MfgOrderId && m.ProductId == a.ProductId).Sum(m => m.Qty),
                                ReviewedCpltQty = _DbContext.ProdCpltOrder.Where(m => m.MfgOrderId == a.MfgOrderId && m.ProductId == a.ProductId && m.ReviewedAt != null).Sum(m => m.Qty),
                                UnReviewedCpltQty = _DbContext.ProdCpltOrder.Where(m => m.MfgOrderId == a.MfgOrderId && m.ProductId == a.ProductId && m.ReviewedAt == null).Sum(m => m.Qty)
                            };

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                var result = query.ToQueryResultByCondition(queryCondition);
                FillLatestReleasedRouting(result.Collection);
                FillUnscheduledWorkOrders(result.Collection);
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 按 RoutingVersion 选取产品已发布工艺路线中的最新版本，填充到订单列表
        /// </summary>
        private void FillLatestReleasedRouting(List<MfgOrderDto> orders)
        {
            if (orders == null || orders.Count == 0)
                return;

            var productIds = orders.Select(m => m.ProductId).Distinct().ToList();
            var releaseStatus = RoutingStatus.Release.ToInt32();
            var routings = _DbContext.Routing.AsNoTracking()
                .Where(r => productIds.Contains(r.ProductId) && r.RoutingStatus == releaseStatus)
                .Select(r => new { r.ProductId, r.RoutingId, r.RoutingName, r.RoutingDesignNo, r.RoutingVersion })
                .ToList();

            var latestByProduct = routings
                .GroupBy(r => r.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(r => ParseRoutingVersionKey(r.RoutingVersion))
                        .ThenByDescending(r => r.RoutingId)
                        .First());

            foreach (var order in orders)
            {
                if (!latestByProduct.TryGetValue(order.ProductId, out var routing))
                    continue;

                order.RoutingId = routing.RoutingId;
                order.RoutingName = routing.RoutingName;
                order.RoutingDesignNo = routing.RoutingDesignNo;
                order.RoutingVersion = routing.RoutingVersion;
            }
        }

        /// <summary>
        /// 将 RoutingVersion（如 1.0 / 1.9 / 2.0）转为可比较的数值键；无法解析时返回 0。
        /// </summary>
        private static long ParseRoutingVersionKey(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return 0;

            var parts = version.Trim().Split('.');
            if (parts.Length >= 2
                && int.TryParse(parts[0], out var major)
                && int.TryParse(parts[1], out var minor))
                return ((long)major * 10000) + minor;

            if (parts.Length == 1 && int.TryParse(parts[0], out major))
                return (long)major * 10000;

            return 0;
        }

        /// <summary>
        /// 为生产订单列表填充未排工序任务（仅 UnscheduledQty &gt; 0）
        /// </summary>
        private void FillUnscheduledWorkOrders(List<MfgOrderDto> orders)
        {
            if (orders == null || orders.Count == 0)
                return;

            var productIds = orders.Select(m => m.ProductId).Distinct().ToList();
            var mfgOrderIds = orders.Select(m => m.MfgOrderId).ToList();
            var routingIds = orders.Where(m => m.RoutingId.HasValue && m.RoutingId.Value > 0)
                .Select(m => m.RoutingId.Value).Distinct().ToList();

            var bomReleaseStatus = BomStatus.Release.ToInt32();
            var bomList = _DbContext.Bom.AsNoTracking()
                .Include(b => b.BomOutput).ThenInclude(o => o.Product)
                .Where(m => productIds.Contains(m.ProductId) && m.BomStatus == bomReleaseStatus)
                .ToList();
            var bomByProduct = bomList
                .GroupBy(m => m.ProductId)
                .ToDictionary(g => g.Key, g => g.First());

            var routingOperations = _DbContext.RoutingOperation.AsNoTracking()
                .Where(m => routingIds.Contains(m.RoutingId))
                .OrderBy(m => m.OperationSn)
                .ToList();
            var opsByRouting = routingOperations
                .GroupBy(m => m.RoutingId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var operationIds = routingOperations.Select(m => m.OperationId).Distinct().ToList();
            var centerAsgmts = _DbContext.RoutingCenterAsgmt.AsNoTracking()
                .Include(m => m.WorkCenter).ThenInclude(w => w.Area)
                .Where(m => operationIds.Contains(m.OperationId))
                .Select(m => new RoutingCenterAsgmtDto
                {
                    Id = m.Id,
                    OperationId = m.OperationId,
                    AreaId = m.WorkCenter.AreaId,
                    AreaName = m.WorkCenter.Area.AreaName,
                    WorkCenterId = m.WorkCenterId,
                    WorkCenterName = m.WorkCenter.WorkCenterName
                })
                .ToList();
            var centersByOperation = centerAsgmts
                .GroupBy(m => m.OperationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var scheduledQtys = _DbContext.WorkOrder.AsNoTracking()
                .Where(m => mfgOrderIds.Contains(m.MfgOrderId))
                .GroupBy(m => new { m.MfgOrderId, m.OperationId })
                .Select(g => new { g.Key.MfgOrderId, g.Key.OperationId, Qty = g.Sum(x => x.Qty) })
                .ToList()
                .ToDictionary(m => (m.MfgOrderId, m.OperationId), m => m.Qty);

            foreach (var item in orders)
            {
                if (!item.RoutingId.HasValue || item.RoutingId.Value <= 0)
                    continue;
                if (!opsByRouting.TryGetValue(item.RoutingId.Value, out var operations) || operations.Count == 0)
                    continue;

                bomByProduct.TryGetValue(item.ProductId, out var bom);
                var bomOutput = bom?.BomOutput.FirstOrDefault(o => o.ProductId == item.ProductId)
                    ?? bom?.BomOutput.FirstOrDefault();

                foreach (var operation in operations)
                {
                    decimal expectedQty;
                    int productId;
                    string productCode;
                    string productName;
                    string productModelNo;

                    if (bomOutput != null)
                    {
                        expectedQty = item.Qty * (bomOutput.NQuantity / bomOutput.DQuantity);
                        productId = bomOutput.ProductId;
                        productCode = bomOutput.Product.InventoryCode;
                        productName = bomOutput.Product.InventoryName;
                        productModelNo = bomOutput.Product.InventoryModelNo;
                    }
                    else
                    {
                        expectedQty = item.Qty;
                        productId = item.ProductId;
                        productCode = item.ProductCode;
                        productName = item.ProductName;
                        productModelNo = item.ProductModelNo;
                    }

                    scheduledQtys.TryGetValue((item.MfgOrderId, operation.OperationId), out var scheduledQty);
                    var unscheduledQty = expectedQty - scheduledQty;
                    if (unscheduledQty <= 0)
                        continue;

                    var workOrderUnscheduled = new WorkOrderUnscheduledDto
                    {
                        MfgOrderId = item.MfgOrderId,
                        MfgOrderNo = item.MfgOrderNo,
                        OperationId = operation.OperationId,
                        OperationName = operation.OperationName,
                        OperationSn = operation.OperationSn,
                        ProductId = productId,
                        ProductCode = productCode,
                        ProductName = productName,
                        ProductModelNo = productModelNo,
                        UnscheduledQty = unscheduledQty,
                        SetupTime = operation.SetupTime,
                        TeardownTime = operation.TeardownTime,
                        LaborTime = operation.LaborTime,
                        StandardTime = operation.StandardTime
                    };

                    if (centersByOperation.TryGetValue(operation.OperationId, out var centers))
                        workOrderUnscheduled.RoutingCenterAsgmt = centers;

                    item.WorkOrderUnscheduledList.Add(workOrderUnscheduled);
                }
            }
        }

        public void CheckMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32();
                    model.ReviewedBy = userId;
                    model.ReviewedAt = DateTime.Now;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCheckMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = MfgOrderStatus.Created.ToInt32();
                    model.ReviewedBy = null;
                    model.ReviewedAt = null;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CloseMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = (int)MfgOrderStatus.Closed;
                    model.ClosedBy = userId;
                    model.ClosedAt = DateTime.Now;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CpltMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = (int)MfgOrderStatus.Completed;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void AutoCloneRoutingForMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var targetMfgOrder = _DbContext.MfgOrder.Find(id);
                    if (targetMfgOrder == null)
                        throw new BusinessException("制造订单不存在");

                    if (targetMfgOrder.AreaId <= 0)
                        throw new BusinessException($"制造订单【{targetMfgOrder.MfgOrderNo}】未指定区域，无法自动复制工艺路线");

                    if (_DbContext.Routing.Any(r => r.ProductId == targetMfgOrder.ProductId
                        && r.RoutingStatus == RoutingStatus.Release.ToInt32()))
                        throw new BusinessException($"产品已存在已发行工艺路线，不可重复复制");

                    var releaseStatus = RoutingStatus.Release.ToInt32();
                    var source = _DbContext.MfgOrder.AsNoTracking()
                        .Where(m => m.AreaId == targetMfgOrder.AreaId
                            && m.MfgOrderStatus != (int)MfgOrderStatus.Created)
                        .OrderByDescending(m => m.ReviewedAt ?? m.CreatedAt)
                        .Select(m => new
                        {
                            MfgOrder = m,
                            Routing = _DbContext.Routing.AsNoTracking()
                                .Include(r => r.RoutingOperation)
                                .Where(r => r.ProductId == m.ProductId && r.RoutingStatus == releaseStatus)
                                .OrderByDescending(r => r.RoutingId)
                                .FirstOrDefault()
                        })
                        .FirstOrDefault();
                    if (source == null)
                        throw new BusinessException($"未在区域中找到可参考的制造订单，无法自动复制工艺路线");
                    if (source.Routing == null)
                        throw new BusinessException($"参考制造订单【{source.MfgOrder.MfgOrderNo}】的产品未配置已发行的工艺路线");

                    var sourceMfgOrder = source.MfgOrder;
                    var sourceRouting = source.Routing;

                    var now = DateTime.Now;
                    var newRouting = new Routing
                    {
                        RoutingId = 0,
                        ProductId = targetMfgOrder.ProductId,
                        RoutingName = "自动生成",
                        RoutingDesignNo = string.Empty,
                        RoutingType = sourceRouting.RoutingType,
                        RoutingScope = sourceRouting.RoutingScope,
                        RoutingStatus = RoutingStatus.Release.ToInt32(),
                        RoutingVersion = "1.0",
                        DesignedBy = userId,
                        DesignedAt = now,
                        ReviewedBy = userId,
                        ReviewedAt = now,
                        ReleasedBy = userId,
                        ReleasedAt = now,
                        Memo = $"从制造订单【{sourceMfgOrder.MfgOrderNo}】自动复制",
                    };
                    _DbContext.Routing.Add(newRouting);
                    _DbContext.SaveChanges();

                    foreach (var srcOp in sourceRouting.RoutingOperation.OrderBy(o => o.OperationSn))
                    {
                        _DbContext.RoutingOperation.Add(new RoutingOperation
                        {
                            OperationId = 0,
                            RoutingId = newRouting.RoutingId,
                            OperationExecMode = srcOp.OperationExecMode,
                            OperationName = srcOp.OperationName,
                            OperationSn = srcOp.OperationSn,
                            SetupTime = srcOp.SetupTime,
                            TeardownTime = srcOp.TeardownTime,
                            RunTime = srcOp.RunTime,
                            LaborTime = srcOp.LaborTime,
                            StandardTime = srcOp.StandardTime,
                            Memo = srcOp.Memo,
                        });
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region WorkOrder

        /// <summary>
        /// 创建生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void CreateWorkOrder(WorkOrderDto entity)
        {
            try
            {
                //单据号检查
                if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                    throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");

                if (entity.Qty <= 0)
                    throw new BusinessException($"订单数量不可为0或者小于0");
                if (entity.CreatedBy <= 0)
                    throw new BusinessException("创建人不能为空");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //生产工单
                    var model = new WorkOrder()
                    {
                        WorkOrderId = 0,
                        MfgOrderId = entity.MfgOrderId,
                        ProductId = entity.ProductId,
                        WorkOrderType = entity.WorkOrderType > 0 ? entity.WorkOrderType : WorkOrderType.Common.ToInt32(),
                        LinkedWorkOrderId = entity.LinkedWorkOrderId,
                        OperationId = entity.OperationId,
                        WorkOrderNo = entity.WorkOrderNo,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        WorkOrderDate = entity.WorkOrderDate,
                        Qty = entity.Qty,
                        PlanStartAt = entity.PlanStartAt,
                        PlanEndAt = entity.PlanEndAt,
                        Memo = entity.Memo,
                        CreatedBy = entity.CreatedBy,
                        CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                    };
                    _DbContext.WorkOrder.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.WorkCenterId > 0)
                    {
                        var workOrderCenterAsgmt = new WorkOrderCenterAsgmt()
                        {
                            Id = 0,
                            WorkCenterId = entity.WorkCenterId,
                            WorkOrderId = model.WorkOrderId,
                            RcdStatus = RcdStatus.Active.ToInt32(),
                            RcdTimestamp = DateTime.Now
                        };
                        _DbContext.WorkOrderCenterAsgmt.Add(workOrderCenterAsgmt);
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 编辑生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void UpdateWorkOrder(WorkOrderDto entity)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.WorkOrder
                    .FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可更改
                if (model.WorkOrderStatus != (int)WorkOrderStatus.Created)
                    throw new BusinessException($"当前生产订单不是新建状态，不可编辑");

                //单据号检查
                if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo && m.WorkOrderId != entity.WorkOrderId))
                    throw new BusinessException("$当前单据号【{entity.WorkOrderNo}】重复");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //更新生产订单
                    model.MfgOrderId = entity.MfgOrderId;
                    model.WorkOrderType = entity.WorkOrderType;
                    model.LinkedWorkOrderId = entity.LinkedWorkOrderId;
                    model.OperationId = entity.OperationId;
                    model.ProductId = entity.ProductId;
                    model.WorkOrderDate = entity.WorkOrderDate;
                    model.WorkOrderNo = entity.WorkOrderNo;
                    model.WorkOrderDate = entity.WorkOrderDate;
                    model.Qty = entity.Qty;
                    model.PlanStartAt = entity.PlanStartAt;
                    model.PlanEndAt = entity.PlanEndAt;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == model.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();

                    if (workOrderCenterAsgmt == null)
                    {
                        if (entity.WorkCenterId > 0)
                        {
                            _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                            {
                                Id = 0,
                                WorkCenterId = entity.WorkCenterId,
                                WorkOrderId = model.WorkOrderId,
                                RcdStatus = RcdStatus.Active.ToInt32(),
                                RcdTimestamp = DateTime.Now
                            });
                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                        {
                            workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                            _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                            {
                                Id = 0,
                                WorkCenterId = entity.WorkCenterId,
                                WorkOrderId = model.WorkOrderId,
                                RcdStatus = RcdStatus.Active.ToInt32(),
                                RcdTimestamp = DateTime.Now
                            });
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                            {
                                workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除生产工单
        /// </summary>
        /// <param name="id"></param>
        public void DeleteWorkOrderByID(int id)
        {
            try
            {
                // 生产订单存在性检查
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                // 生产订单状态检查，非创建状态不可删除
                if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可删除");

                // 增加判断，是否已产生后续记录，如：完工记录

                // 尽量晚启动事务，调整成物理删除
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.WorkOrderToolingAsgmt.RemoveRange(_DbContext.WorkOrderToolingAsgmt.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrderCenterAsgmt.RemoveRange(_DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrderOpRcd.RemoveRange(_DbContext.WorkOrderOpRcd.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrder.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据ID查询生产订单的信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public WorkOrderDto GetWorkOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(b => b.Site).Include(b => b.Dept).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join c in _DbContext.Area.AsNoTracking() on b.AreaId equals c.AreaId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.RoutingOperation.Include(m => m.Routing).AsNoTracking() on a.OperationId equals d.OperationId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join e in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on new { a.WorkOrderId, RcdStatus = RcdStatus.Active.ToInt32() } equals new { e.WorkOrderId, e.RcdStatus } into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkCenter.AsNoTracking() on es.WorkCenterId equals f.WorkCenterId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            join clo in _DbContext.User.AsNoTracking() on a.ClosedBy equals clo.UserId into cloGrp
                            from clo in cloGrp.DefaultIfEmpty()
                            where a.WorkOrderId == id
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderType = a.WorkOrderType,
                                LinkedWorkOrderId = a.LinkedWorkOrderId,
                                RoutingId = ds == null ? 0 : ds.RoutingId,
                                OperationId = a.OperationId,
                                OperationName = ds == null ? "" : ds.OperationName,
                                OperationSn = ds == null ? 0 : ds.OperationSn,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,

                                DeptId = b.Dept.DeptId,
                                DeptCode = b.Dept.DeptCode,
                                DeptName = b.Dept.DeptName,

                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,

                                AreaId = fs == null ? 0 : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaId,
                                AreaCode = fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaCode,
                                AreaName = fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaName,

                                WorkCenterId = es == null ? 0 : es.WorkCenterId,
                                WorkCenterCode = fs == null ? "" : fs.WorkCenterCode,
                                WorkCenterName = fs == null ? "" : fs.WorkCenterName,

                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,

                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId).Sum(m => m.Qty),
                                ReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt != null).Sum(m => m.Qty),
                                UnReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt == null).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == m.WorkOrderId && m.ProductId == a.ProductId).Sum(m => m.BadQty),
                                ReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt != null).Sum(m => m.BadQty),
                                UnReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt == null).Sum(m => m.BadQty),
                                PlanStartAt = a.PlanStartAt,
                                PlanEndAt = a.PlanEndAt,
                                Memo = a.Memo,

                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                ClosedBy = a.ClosedBy,
                                ClosedByName = clo != null ? clo.UserName : "",
                                ClosedAt = a.ClosedAt,
                                WorkOrderNonFai = _DbContext.WorkOrderNonFai.Where(m => m.WorkOrderId == a.WorkOrderId).Select(m => new WorkOrderNonFaiDto()
                                {
                                    Id = m.Id,
                                    WorkOrderId = m.WorkOrderId,
                                    CreateAt = m.CreateAt,
                                    CreateBy = m.CreateBy,
                                    Memo = m.Memo
                                }).FirstOrDefault()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"查询的生产订单不存在");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据筛选条件查询生产订单的信息，并排序分页
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        public QueryResult<WorkOrderDto> GetWorkOrderList(QueryCondition queryCondition)
        {
            try
            {
                var activeRcdStatus = RcdStatus.Active.ToInt32();
                var controlPlanStage = (int)SipType.IPQC;
                var inspType = (int)InspType.FirstArticleInspection;
                var latestActiveAsgmtIds = _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                    .Where(e => e.RcdStatus == activeRcdStatus)
                    .ToList()
                    .GroupBy(e => e.WorkOrderId)
                    .Select(g => g.OrderByDescending(x => x.RcdTimestamp).ThenByDescending(x => x.Id).First().Id)
                    .ToList();

                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(b => b.Site).Include(b => b.Dept).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join c in _DbContext.Area.AsNoTracking() on b.AreaId equals c.AreaId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.RoutingOperation.Include(m => m.Routing).AsNoTracking() on a.OperationId equals d.OperationId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join es in _DbContext.WorkOrderCenterAsgmt.AsNoTracking().Where(e => latestActiveAsgmtIds.Contains(e.Id)) on a.WorkOrderId equals es.WorkOrderId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkCenter.AsNoTracking() on es.WorkCenterId equals f.WorkCenterId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            join clo in _DbContext.User.AsNoTracking() on a.ClosedBy equals clo.UserId into cloGrp
                            from clo in cloGrp.DefaultIfEmpty()
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderType = a.WorkOrderType,
                                LinkedWorkOrderId = a.LinkedWorkOrderId,
                                RoutingId = ds == null ? 0 : ds.RoutingId,
                                OperationId = a.OperationId,
                                OperationName = ds == null ? "" : ds.OperationName,
                                OperationSn = ds == null ? 0 : ds.OperationSn,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,

                                DeptId = b.Dept.DeptId,
                                DeptCode = b.Dept.DeptCode,
                                DeptName = b.Dept.DeptName,

                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,

                                AreaId = fs == null ? 0 : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaId,
                                AreaCode = fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaCode,
                                AreaName = fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaName,

                                WorkCenterId = es == null ? 0 : es.WorkCenterId,
                                WorkCenterCode = fs == null ? "" : fs.WorkCenterCode,
                                WorkCenterName = fs == null ? "" : fs.WorkCenterName,

                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,

                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId).Sum(m => m.Qty),
                                ReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt != null).Sum(m => m.Qty),
                                UnReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt == null).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == m.WorkOrderId && m.ProductId == a.ProductId).Sum(m => m.BadQty),
                                ReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt != null).Sum(m => m.BadQty),
                                UnReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ProductId == a.ProductId && m.ReviewedAt == null).Sum(m => m.BadQty),
                                PlanStartAt = a.PlanStartAt,
                                PlanEndAt = a.PlanEndAt,
                                Memo = a.Memo,

                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                ClosedBy = a.ClosedBy,
                                ClosedByName = clo != null ? clo.UserName : "",
                                ClosedAt = a.ClosedAt,

                                FirstArticleInspOrder = _DbContext.InspOrder.
                                Where(m => m.ControlPlanStage == controlPlanStage && m.InspType == inspType && m.SourceId == a.WorkOrderId && m.SourceType == "WorkOrder").
                                OrderByDescending(m => m.ReviewedAt).
                                Select(m => new InspOrderDto
                                {
                                    InspOrderId = m.InspOrderId,
                                    InspOrderDate = m.InspOrderDate,
                                    InspOrderNo = m.InspOrderNo,
                                    InspOrderStatus = m.InspOrderStatus,
                                    SourceType = m.SourceType,
                                    SourceId = m.SourceId,
                                    ControlPlanStage = m.ControlPlanStage,
                                    InventoryId = m.InventoryId,
                                    BatchNo = m.BatchNo,
                                    SipId = m.SipId,
                                    InspType = m.InspType,
                                    Qty = m.Qty,
                                    QualifiedQty = m.QualifiedQty,
                                    Memo = m.Memo,
                                    CreatedBy = m.CreatedBy,
                                    CreatedAt = m.CreatedAt,
                                    ReviewedBy = m.ReviewedBy,
                                    ReviewedAt = m.ReviewedAt,
                                    GeneratedBy = m.GeneratedBy,
                                    GeneratedAt = m.GeneratedAt,
                                    JudgedBy = m.JudgedBy,
                                    JudgedAt = m.JudgedAt,
                                    InspResult = m.InspResult
                                }).
                                FirstOrDefault(),
                                WorkOrderNonFai = _DbContext.WorkOrderNonFai.Where(m => m.WorkOrderId == a.WorkOrderId).Select(m => new WorkOrderNonFaiDto()
                                {
                                    Id = m.Id,
                                    WorkOrderId = m.WorkOrderId,
                                    CreateAt = m.CreateAt,
                                    CreateBy = m.CreateBy,
                                    Memo = m.Memo
                                }).FirstOrDefault()
                            };

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Site"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        int siteId = Convert.ToInt32(value);
                        query = query.Where(m => m.SiteId == siteId);
                    }
                }

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                var effectiveCondition = queryCondition ?? new QueryCondition();
                var sortConditions = effectiveCondition.SortConditions != null
                    ? new List<QuerySorter>(effectiveCondition.SortConditions)
                    : new List<QuerySorter>();
                if (!sortConditions.Any(s => string.Equals(s.FieldName, nameof(WorkOrderDto.WorkOrderId), StringComparison.OrdinalIgnoreCase)))
                {
                    sortConditions.Add(new QuerySorter
                    {
                        FieldName = nameof(WorkOrderDto.WorkOrderId),
                        Operator = QuerySortMethod.ASC
                    });
                }

                effectiveCondition = new QueryCondition
                {
                    FilterConditions = effectiveCondition.FilterConditions,
                    SortConditions = sortConditions,
                    PageCondition = effectiveCondition.PageCondition
                };

                return query.ToQueryResultByCondition(effectiveCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CheckWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Include(a => a.WorkOrderCenterAsgmt).FirstOrDefault(a => a.WorkOrderId == id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单不是新建状态，不可发布");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 增加判断，没有绑定工作中心，不允许审核
                    if (model.WorkOrderCenterAsgmt == null || model.WorkOrderCenterAsgmt.Count <= 0)
                        throw new BusinessException($"当前工单未绑定生产中心，不可发布");

                    if (!model.WorkOrderCenterAsgmt.Any(a => a.RcdStatus == RcdStatus.Active.ToInt32()))
                        throw new BusinessException($"当前工单未绑定有效的生产中心，不可发布");

                    model.WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32();
                    model.ReviewedBy = userId;
                    model.ReviewedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCheckWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Scheduled.ToInt32())
                    throw new BusinessException($"当前工单不是下达状态，不可取消发布");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                    model.ReviewedBy = null;
                    model.ReviewedAt = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CheckWorkOrders(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var id in ids)
                    {
                        var model = _DbContext.WorkOrder.Include(a => a.WorkOrderCenterAsgmt).FirstOrDefault(a => a.WorkOrderId == id);
                        if (model == null)
                            throw new BusinessException($"当前工单不存在");

                        if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                            throw new BusinessException($"当前工单不是新建状态，不可发布");

                        // 增加判断，没有绑定工作中心，不允许审核
                        if (model.WorkOrderCenterAsgmt == null || model.WorkOrderCenterAsgmt.Count <= 0)
                            throw new BusinessException($"当前工单未绑定生产中心，不可发布");

                        if (!model.WorkOrderCenterAsgmt.Any(a => a.RcdStatus == RcdStatus.Active.ToInt32()))
                            throw new BusinessException($"当前工单未绑定有效的生产中心，不可发布");

                        var mfgOrder = _DbContext.MfgOrder.FirstOrDefault(m => m.MfgOrderId == model.MfgOrderId);
                        if (mfgOrder == null)
                            throw new BusinessException($"工单【{model.WorkOrderNo}】关联的制造订单不存在");
                        var totalWorkOrderQty = _DbContext.WorkOrder
                            .Where(w => w.MfgOrderId == model.MfgOrderId)
                            .Sum(w => w.Qty);
                        if (totalWorkOrderQty > mfgOrder.Qty)
                            throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】的工单总数量 {totalWorkOrderQty} 超过制造订单数量 {mfgOrder.Qty}，不可发布");

                        model.WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32();
                        model.ReviewedBy = userId;
                        model.ReviewedAt = DateTime.Now;
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCheckWorkOrders(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var id in ids)
                    {
                        var model = _DbContext.WorkOrder.Find(id);
                        if (model == null)
                            throw new BusinessException($"当前工单不存在");

                        if (model.WorkOrderStatus != WorkOrderStatus.Scheduled.ToInt32())
                            throw new BusinessException($"当前工单不是下达状态，不可取消发布");

                        model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                        model.ReviewedBy = null;
                        model.ReviewedAt = null;
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SplitWorkOrder(List<WorkOrderDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        //生产订单存在性检查
                        var model = _DbContext.WorkOrder.FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId);
                        if (model == null)
                        {
                            //单据号检查
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                                throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");

                            if (entity.Qty <= 0)
                                throw new BusinessException($"订单数量不可为0或者小于0");

                            //生产工单
                            var workOrder = new WorkOrder()
                            {
                                WorkOrderId = 0,
                                MfgOrderId = entity.MfgOrderId,
                                ProductId = entity.ProductId,
                                WorkOrderType = entity.WorkOrderType,
                                OperationId = entity.OperationId,
                                WorkOrderNo = entity.WorkOrderNo,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                WorkOrderDate = entity.WorkOrderDate,
                                Qty = entity.Qty,
                                PlanStartAt = entity.PlanStartAt,
                                PlanEndAt = entity.PlanEndAt,
                                Memo = entity.Memo,
                                CreatedBy = entity.CreatedBy,
                                CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                            };
                            _DbContext.WorkOrder.Add(workOrder);
                            _DbContext.SaveChanges();

                            if (entity.WorkCenterId > 0)
                            {
                                var workOrderCenterAsgmt = new WorkOrderCenterAsgmt()
                                {
                                    Id = 0,
                                    WorkCenterId = entity.WorkCenterId,
                                    WorkOrderId = workOrder.WorkOrderId,
                                    RcdStatus = RcdStatus.Active.ToInt32(),
                                    RcdTimestamp = DateTime.Now
                                };
                                _DbContext.WorkOrderCenterAsgmt.Add(workOrderCenterAsgmt);
                                _DbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            //生产订单状态检查，非创建状态不可更改
                            if (model.WorkOrderStatus != (int)WorkOrderStatus.Created)
                                throw new BusinessException($"当前生产订单不是新建状态，不可拆分");

                            //单据号检查
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo && m.WorkOrderId != entity.WorkOrderId))
                                throw new BusinessException("$当前单据号【{entity.WorkOrderNo}】重复");

                            //更新生产订单
                            model.MfgOrderId = entity.MfgOrderId;
                            model.WorkOrderType = entity.WorkOrderType;
                            model.OperationId = entity.OperationId;
                            model.ProductId = entity.ProductId;
                            model.WorkOrderDate = entity.WorkOrderDate;
                            model.WorkOrderNo = entity.WorkOrderNo;
                            model.WorkOrderDate = entity.WorkOrderDate;
                            model.Qty = entity.Qty;
                            model.PlanStartAt = entity.PlanStartAt;
                            model.PlanEndAt = entity.PlanEndAt;
                            model.Memo = entity.Memo;
                            _DbContext.SaveChanges();

                            var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == model.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();

                            if (workOrderCenterAsgmt == null)
                            {
                                if (entity.WorkCenterId > 0)
                                {
                                    _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                    {
                                        Id = 0,
                                        WorkCenterId = entity.WorkCenterId,
                                        WorkOrderId = model.WorkOrderId,
                                        RcdStatus = RcdStatus.Active.ToInt32(),
                                        RcdTimestamp = DateTime.Now
                                    });
                                    _DbContext.SaveChanges();
                                }
                            }
                            else
                            {
                                if (entity.WorkCenterId > 0)
                                {
                                    if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                                    {
                                        workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                                        _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                        {
                                            Id = 0,
                                            WorkCenterId = entity.WorkCenterId,
                                            WorkOrderId = model.WorkOrderId,
                                            RcdStatus = RcdStatus.Active.ToInt32(),
                                            RcdTimestamp = DateTime.Now
                                        });
                                        _DbContext.SaveChanges();
                                    }
                                    else
                                    {
                                        if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                                        {
                                            workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                            _DbContext.SaveChanges();
                                        }
                                    }
                                }
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SaveWorkOrder(List<WorkOrderDto> entities)
        {
            try
            {
                if (entities == null || entities.Count == 0)
                    throw new BusinessException("工单数据不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        if (entity == null)
                            throw new BusinessException("工单数据不能为空");

                        var model = entity.WorkOrderId > 0
                            ? _DbContext.WorkOrder.FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId)
                            : null;

                        if (model == null)
                        {
                            if (string.IsNullOrWhiteSpace(entity.WorkOrderNo))
                                throw new BusinessException("工单号不能为空");
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                                throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");
                            if (entity.MfgOrderId <= 0)
                                throw new BusinessException("生产订单不能为空");
                            if (entity.Qty <= 0)
                                throw new BusinessException("订单数量不可为0或者小于0");

                            var workOrder = new WorkOrder
                            {
                                MfgOrderId = entity.MfgOrderId,
                                ProductId = entity.ProductId,
                                WorkOrderType = entity.WorkOrderType > 0 ? entity.WorkOrderType : WorkOrderType.Common.ToInt32(),
                                LinkedWorkOrderId = entity.LinkedWorkOrderId,
                                OperationId = entity.OperationId,
                                WorkOrderNo = entity.WorkOrderNo,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                WorkOrderDate = entity.WorkOrderDate,
                                Qty = entity.Qty,
                                PlanStartAt = entity.PlanStartAt,
                                PlanEndAt = entity.PlanEndAt,
                                Memo = entity.Memo ?? "",
                                CreatedBy = entity.CreatedBy,
                                CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                            };
                            _DbContext.WorkOrder.Add(workOrder);
                            _DbContext.SaveChanges();

                            if (entity.WorkCenterId > 0)
                            {
                                _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                                {
                                    WorkCenterId = entity.WorkCenterId,
                                    WorkOrderId = workOrder.WorkOrderId,
                                    RcdStatus = RcdStatus.Active.ToInt32(),
                                    RcdTimestamp = DateTime.Now
                                });
                                _DbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            if (!(model.WorkOrderStatus == (int)WorkOrderStatus.Created
                                || model.WorkOrderStatus == (int)WorkOrderStatus.Scheduled
                                || model.WorkOrderStatus == (int)WorkOrderStatus.Suspended))
                                throw new BusinessException("当前生产订单不是新建、下达或者挂起状态，不可保存");

                            if (string.IsNullOrWhiteSpace(entity.WorkOrderNo))
                                throw new BusinessException("工单号不能为空");
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo && m.WorkOrderId != entity.WorkOrderId))
                                throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");
                            if (entity.MfgOrderId <= 0)
                                throw new BusinessException("生产订单不能为空");
                            if (entity.Qty <= 0)
                                throw new BusinessException("订单数量不可为0或者小于0");

                            model.MfgOrderId = entity.MfgOrderId;
                            model.WorkOrderType = entity.WorkOrderType > 0 ? entity.WorkOrderType : model.WorkOrderType;
                            model.LinkedWorkOrderId = entity.LinkedWorkOrderId;
                            model.OperationId = entity.OperationId;
                            model.ProductId = entity.ProductId;
                            model.WorkOrderDate = entity.WorkOrderDate;
                            model.WorkOrderNo = entity.WorkOrderNo;
                            model.Qty = entity.Qty;
                            model.PlanStartAt = entity.PlanStartAt;
                            model.PlanEndAt = entity.PlanEndAt;
                            model.Memo = entity.Memo ?? "";
                            _DbContext.SaveChanges();

                            var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt
                                .Where(m => m.WorkOrderId == model.WorkOrderId)
                                .OrderByDescending(m => m.RcdTimestamp)
                                .FirstOrDefault();
                            if (workOrderCenterAsgmt == null)
                            {
                                if (entity.WorkCenterId > 0)
                                {
                                    _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                                    {
                                        WorkCenterId = entity.WorkCenterId,
                                        WorkOrderId = model.WorkOrderId,
                                        RcdStatus = RcdStatus.Active.ToInt32(),
                                        RcdTimestamp = DateTime.Now
                                    });
                                    _DbContext.SaveChanges();
                                }
                            }
                            else if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                            {
                                workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                                if (entity.WorkCenterId > 0)
                                {
                                    _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                                    {
                                        WorkCenterId = entity.WorkCenterId,
                                        WorkOrderId = model.WorkOrderId,
                                        RcdStatus = RcdStatus.Active.ToInt32(),
                                        RcdTimestamp = DateTime.Now
                                    });
                                }
                                _DbContext.SaveChanges();
                            }
                            else if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                            {
                                workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void StartWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Scheduled.ToInt32())
                    throw new BusinessException($"当前工单不是下达状态，无法启动");

                ValidateWorkOrderCenterForRun(id, model);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Start, userId, memo);

                    var mfgOrder = _DbContext.MfgOrder.Find(model.MfgOrderId)
                        ?? throw new BusinessException($"关联制造订单不存在");
                    if (mfgOrder.MfgOrderStatus != (int)MfgOrderStatus.InProcess)
                    {
                        if (mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Closed ||
                            mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Completed ||
                            mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Stocked)
                            throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】已结束，无法启动工单");

                        mfgOrder.MfgOrderStatus = MfgOrderStatus.InProcess.ToInt32();
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ResumeWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Suspended.ToInt32())
                    throw new BusinessException($"当前工单不是挂起状态，无法恢复");

                ValidateWorkOrderCenterForRun(id, model);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Resume, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CloseWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为关闭状态，无需再次关闭");

                if (_DbContext.WorkCpltOrder.Any(m => m.WorkOrderId == id && m.ReviewedBy == null))
                {
                    throw new BusinessException($"当前工单存在未审核的报工，无法关闭");
                }

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ClosedBy = userId;
                    model.ClosedAt = DateTime.Now;
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Close, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCloseWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为非关闭状态，无需取消关闭");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ClosedBy = null;
                    model.ClosedAt = null;
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Start, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CpltWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单为创建状态，无需完工");

                if (model.WorkOrderStatus == WorkOrderStatus.Scheduled.ToInt32())
                    throw new BusinessException($"当前工单为待生产状态，无需完工");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Complete, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCpltWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Completed.ToInt32())
                    throw new BusinessException($"当前工单为非完成状态，无需取消完成");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Start, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SuspendWorkOrder(int id, int userId, string memo = "")
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.InProcess.ToInt32())
                    throw new BusinessException($"当前工单不是执行状态，无法挂起");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyWorkOrderOp(_DbContext, model, WorkOrderOpType.Suspend, userId, memo);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<WorkOrderAutoCpltDto> GetWorkOrderAutoCpltQty(List<int> ids)
        {
            try
            {
                List<WorkOrderAutoCpltDto> result = new List<WorkOrderAutoCpltDto>();
                var endDateTime = DateTime.Now;
                foreach (var id in ids)
                {
                    WorkOrderAutoCpltDto dto = new WorkOrderAutoCpltDto() { WorkOrderId = id, CurrentDateTime = endDateTime };
                    var activeRcdStatus = RcdStatus.Active.ToInt32();
                    var latestActiveAsgmt = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkCenter).AsNoTracking()
                        .Where(e => e.RcdStatus == activeRcdStatus && e.WorkOrderId == id)
                        .OrderByDescending(x => x.RcdTimestamp)
                        .ThenByDescending(x => x.Id)
                        .FirstOrDefault();
                    if (latestActiveAsgmt != null)
                    {
                        //对比工单最后一次启动时间，与工单最后一次报工时间，最近的时间即为当前统计的开始时间
                        var resumeStatus = WorkOrderOpType.Resume.ToInt32();
                        var startStatus = WorkOrderOpType.Start.ToInt32();
                        var latestProductStatus = _DbContext.WorkOrderOpRcd.Where(m => m.WorkOrderId == id && (m.OpType == resumeStatus || m.OpType == startStatus)).OrderByDescending(m => m.OpDateTime).FirstOrDefault();
                        if (latestProductStatus != null)
                        {
                            dto.LastestProductDateTime = latestProductStatus.OpDateTime;
                            var startDateTime = latestProductStatus.OpDateTime;
                            var latestWorkCpltOrder = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == id).OrderByDescending(m => m.CreatedAt).FirstOrDefault();
                            if (latestWorkCpltOrder != null)
                            {
                                dto.LastestCpltDateTime = latestWorkCpltOrder.CreatedAt;
                                if (latestWorkCpltOrder.CreatedAt > startDateTime)
                                {
                                    startDateTime = latestWorkCpltOrder.CreatedAt;
                                }
                            }
                            var workUnit = _DbContext.WorkUnit.Where(m => m.WorkCenterId == latestActiveAsgmt.WorkCenterId).Include(m => m.EqUnitAsgmt).FirstOrDefault();
                            if (workUnit != null && workUnit.EqUnitAsgmt != null && workUnit.EqUnitAsgmt.Count > 0)
                            {
                                var eqUnitAsgmt = workUnit.EqUnitAsgmt.Where(m => m.IsHost).FirstOrDefault();
                                if (eqUnitAsgmt != null)
                                {
                                    var setupRecord = _DbContext.ToolingSetupRecord.Where(m => m.WorkUnitId == workUnit.WorkUnitId).OrderByDescending(m => m.BeginAt).FirstOrDefault();
                                    if (setupRecord != null && setupRecord.ToolingSetupType == (int)ToolingSetupType.Setup)
                                    {
                                        var tooling = _DbContext.Tooling.Find(setupRecord.ToolingId);
                                        var mold = _DbContext.InjectionMold.Where(m => m.ToolingId == tooling.ToolingId).FirstOrDefault();
                                        if (mold != null && mold.UsefulCavityQty > 0)
                                        {
                                            var eq = _DbContext.Eq.Find(eqUnitAsgmt.EqId);
                                            var eqCycleCountTag = _DbContext.DigitalEntityParamItem.Include(a => a.Param).Where(a => a.DigitalEntityId == eq.DigitalEntityId && a.Param.ParamCode == "CycleCount").FirstOrDefault();
                                            if (eqCycleCountTag != null)
                                            {
                                                var datas = (from a in _DbContext.ts_tag_orig.AsNoTracking()
                                                             where a.timestamp > startDateTime && a.timestamp <= endDateTime && a.tagid == eqCycleCountTag.TagId
                                                             orderby a.timestamp
                                                             select new
                                                             {
                                                                 a.tagid,
                                                                 a.tagvalue,
                                                                 a.timestamp
                                                             }).ToList();

                                                var diffs = new List<decimal>();
                                                if (datas.Count > 1)
                                                {
                                                    var minus = datas[0].tagvalue;
                                                    for (int i = 1; i < datas.Count; i++)
                                                    {
                                                        var current = datas[i].tagvalue;
                                                        try
                                                        {
                                                            diffs.Add(Convert.ToDecimal(datas[i].tagvalue) - Convert.ToDecimal(minus));
                                                            minus = datas[i].tagvalue;
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            continue;
                                                        }
                                                    }
                                                }
                                                dto.CurrentCpltQty = Convert.ToInt32(mold.UsefulCavityQty * Math.Round(diffs.Where(m => m > 0).Sum(), 2));
                                            }
                                            else
                                            {
                                                throw new Exception("设备 [" + eq.EqName + "] 未绑定合模参数");
                                            }
                                        }
                                        else
                                        {
                                            if (mold == null)
                                            {
                                                throw new Exception("工具 [" + tooling.ToolingName + "] 不是模具");
                                            }
                                            else
                                            {
                                                throw new Exception("模具 [" + tooling.ToolingName + "] 未设置可用穴数");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        throw new Exception("生产中心 [" + latestActiveAsgmt.WorkCenter.WorkCenterName + "] 未上模");
                                    }
                                }
                                else
                                {
                                    throw new Exception("生产中心 [" + latestActiveAsgmt.WorkCenter.WorkCenterName + "] -工作单元 [" + workUnit.WorkUnitName + "] 未设置主机");
                                }
                            }
                            else
                            {
                                throw new Exception("生产中心 [" + latestActiveAsgmt.WorkCenter.WorkCenterName + "] 未设置工作单元");
                            }
                        }
                    }
                    else
                    {
                        var workOrder = _DbContext.WorkOrder.Find(id);
                        throw new Exception("工单 [" + workOrder.WorkOrderNo + "] 处于非生产状态");
                    }
                    result.Add(dto);
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region WorkCpltOrder

        public void CreateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("完工单数据不能为空");
                var createdBy = entity.CreatedBy > 0 ? entity.CreatedBy : entity.OpUserId;
                if (createdBy <= 0) throw new BusinessException("创建人不能为空");
                var createdAt = entity.CreatedAt != default ? entity.CreatedAt
                    : (entity.OpDateTime != default ? entity.OpDateTime : DateTime.Now);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new WorkCpltOrder
                    {
                        WorkCpltOrderId = 0,
                        WorkOrderId = entity.WorkOrderId,
                        WorkCpltOrderDate = entity.WorkCpltOrderDate,
                        ProductId = entity.ProductId,
                        WorkCenterId = entity.WorkCenterId,
                        Qty = entity.Qty,
                        BadQty = entity.BadQty,
                        CreatedBy = createdBy,
                        CreatedAt = createdAt,
                        Memo = entity.Memo,
                    };

                    _DbContext.WorkCpltOrder.Add(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder
                    .FirstOrDefault(a => a.WorkCpltOrderId == entity.WorkCpltOrderId);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("已审核的完工单不可修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderId = entity.WorkOrderId;
                    model.WorkCpltOrderDate = entity.WorkCpltOrderDate;
                    model.ProductId = entity.ProductId;
                    model.WorkCenterId = entity.WorkCenterId;
                    model.Qty = entity.Qty;
                    model.BadQty = entity.BadQty;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteWorkCpltOrderByID(int id)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("已审核的完工单不可删除");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.WorkCpltOrder.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CheckWorkCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("当前完工单已审核");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ReviewedBy = userId;
                    model.ReviewedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnCheckWorkCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt == null)
                    throw new BusinessException("当前完工单未审核");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ReviewedBy = null;
                    model.ReviewedAt = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WorkCpltOrderDto GetWorkCpltOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkCpltOrder.AsNoTracking()
                            join b in _DbContext.WorkOrder.AsNoTracking() on a.WorkOrderId equals b.WorkOrderId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals d.WorkCenterId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            where a.WorkCpltOrderId == id
                            select new WorkCpltOrderDto
                            {
                                WorkCpltOrderId = a.WorkCpltOrderId,
                                WorkOrderId = a.WorkOrderId,
                                WorkOrderNo = b.WorkOrderNo,
                                WorkCpltOrderDate = a.WorkCpltOrderDate,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                ProductModelNo = c.InventoryModelNo,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                Qty = a.Qty,
                                BadQty = a.BadQty,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                Memo = a.Memo,
                                OpUserId = a.CreatedBy,
                                OpUserName = cu != null ? cu.UserName : "",
                                OpDateTime = a.CreatedAt,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("查询的完工单不存在");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<WorkCpltOrderDto> GetWorkCpltOrderList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkCpltOrder.AsNoTracking()
                            join b in _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder) on a.WorkOrderId equals b.WorkOrderId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.Include(m => m.Area).AsNoTracking() on a.WorkCenterId equals d.WorkCenterId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            select new WorkCpltOrderDto
                            {
                                WorkCpltOrderId = a.WorkCpltOrderId,
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderNo = b.MfgOrder.MfgOrderNo,
                                WorkOrderNo = b.WorkOrderNo,
                                WorkCpltOrderDate = a.WorkCpltOrderDate,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                ProductModelNo = c.InventoryModelNo,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                AreaId = d.Area.AreaId,
                                AreaCode = d.Area.AreaCode,
                                AreaName = d.Area.AreaName,
                                Qty = a.Qty,
                                BadQty = a.BadQty,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                Memo = a.Memo,
                                OpUserId = a.CreatedBy,
                                OpUserName = cu != null ? cu.UserName : "",
                                OpDateTime = a.CreatedAt,
                            };

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region ProdCpltOrder

        public int CreateProdCpltOrder(ProdCpltOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("成品完工单数据不能为空");
                var createdBy = entity.CreatedBy > 0 ? entity.CreatedBy : 0;
                if (createdBy <= 0) throw new BusinessException("创建人不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new ProdCpltOrder
                    {
                        ProdCpltOrderId = 0,
                        OrderNo = entity.OrderNo ?? "",
                        OrderStatus = (int)ProdCpltOrderStatus.Create,
                        MfgOrderId = entity.MfgOrderId,
                        ProductId = entity.ProductId,
                        AreaId = entity.AreaId,
                        StorageZoneId = entity.StorageZoneId,
                        StorageCellId = entity.StorageCellId,
                        OrderDate = entity.OrderDate,
                        Qty = entity.Qty,
                        CreatedBy = createdBy,
                        CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                        Memo = entity.Memo,
                        BatchNo = entity.BatchNo ?? "",
                        IsDelete = false,
                        ErpStockInOrderNo = ""
                    };
                    _DbContext.ProdCpltOrder.Add(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                    return model.ProdCpltOrderId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int UpdateProdCpltOrder(ProdCpltOrderDto entity)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(entity.ProdCpltOrderId);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt != null) throw new BusinessException("已审核的成品完工单不可修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderId = entity.MfgOrderId;
                    model.ProductId = entity.ProductId;
                    model.AreaId = entity.AreaId;
                    model.StorageZoneId = entity.StorageZoneId;
                    model.StorageCellId = entity.StorageCellId;
                    model.OrderDate = entity.OrderDate;
                    model.Qty = entity.Qty;
                    model.Memo = entity.Memo;
                    model.BatchNo = entity.BatchNo ?? "";
                    _DbContext.SaveChanges();
                    ts.Commit();
                    return model.ProdCpltOrderId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteProdCpltOrderByID(int id)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(id);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt != null) throw new BusinessException("已审核的成品完工单不可删除");

                model.IsDelete = true;

                //_DbContext.ProdCpltOrder.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool VerifyFQCPassed(int id)
        {
            try
            {
                var fqcOrder = _DbContext.InspOrder.Where(m => m.SourceType == "ProdCpltOrder" && m.SourceId == id).FirstOrDefault();
                if (fqcOrder == null)
                {
                    throw new BusinessException("未做FQC质检单，无法审核入库");
                }
                if (fqcOrder.InspOrderStatus != (int)InspOrderStatus.Review)
                {
                    throw new BusinessException("FQC质检单尚未完成，请等待");
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string CheckProdCpltOrder(List<int> ids, int userId)
        {
            if (ids == null || ids.Count == 0)
                throw new BusinessException("请选择待审核的成品完工单");

            var distinctIds = ids.Distinct().ToList();

            var empNo = _ErpOptions.User;
            if (string.IsNullOrWhiteSpace(empNo))
                throw new BusinessException("未配置鼎捷 ERP 账号（DigiwinTiptopUser），无法推送审核");

            var orderMap = _DbContext.ProdCpltOrder
                .Include(m => m.MfgOrder).ThenInclude(m => m.Dept)
                .Include(m => m.StorageZone)
                .Where(m => distinctIds.Contains(m.ProdCpltOrderId))
                .ToDictionary(m => m.ProdCpltOrderId);

            if (orderMap.Count != distinctIds.Count)
            {
                var missing = distinctIds.Where(id => !orderMap.ContainsKey(id));
                throw new BusinessException($"成品完工单不存在：{string.Join(",", missing)}");
            }

            // 保持入参顺序
            var orders = distinctIds.Select(id => orderMap[id]).ToList();

            var fqcOrders = _DbContext.InspOrder
                .Where(m => m.SourceType == "ProdCpltOrder" && distinctIds.Contains(m.SourceId))
                .ToList();

            string deptCode = null;
            var fqcByOrderId = new Dictionary<int, InspOrder>();

            foreach (var order in orders)
            {
                var orderLabel = string.IsNullOrWhiteSpace(order.OrderNo) ? order.ProdCpltOrderId.ToString() : order.OrderNo;
                if (order.ReviewedAt != null)
                    throw new BusinessException($"成品完工单【{orderLabel}】已审核");

                var fqcOrder = fqcOrders.FirstOrDefault(m => m.SourceId == order.ProdCpltOrderId);
                if (fqcOrder == null)
                    throw new BusinessException($"成品完工单【{orderLabel}】未找到对应FQC记录，不允许入库");
                if (fqcOrder.InspOrderStatus != (int)InspOrderStatus.Review)
                    throw new BusinessException($"成品完工单【{orderLabel}】FQC尚未完成，不允许入库");

                if (string.IsNullOrWhiteSpace(order.MfgOrder?.MfgOrderNo))
                    throw new BusinessException($"成品完工单【{orderLabel}】未关联有效制造订单号，无法推送 ERP");

                if (string.IsNullOrWhiteSpace(order.StorageZone?.StorageZoneCode))
                    throw new BusinessException($"成品完工单【{orderLabel}】未指定成品库区，无法推送 ERP");

                var thisDept = order.MfgOrder?.Dept?.DeptCode;
                if (string.IsNullOrWhiteSpace(thisDept))
                    throw new BusinessException($"成品完工单【{orderLabel}】未指定部门，无法推送 ERP");

                if (deptCode == null)
                    deptCode = thisDept;
                else if (!string.Equals(deptCode, thisDept, StringComparison.Ordinal))
                    throw new BusinessException("所选成品完工单部门不一致，不允许合并入库");

                fqcByOrderId[order.ProdCpltOrderId] = fqcOrder;
            }

            // 第一步：逐单推送 ERP FQC（已有单号则跳过）
            var erpInspByOrderId = new Dictionary<int, string>();
            foreach (var order in orders)
            {
                var orderLabel = string.IsNullOrWhiteSpace(order.OrderNo) ? order.ProdCpltOrderId.ToString() : order.OrderNo;
                var fqcOrder = fqcByOrderId[order.ProdCpltOrderId];
                var erpInspOrderNo = fqcOrder.ErpInspOrderNo;
                if (string.IsNullOrWhiteSpace(erpInspOrderNo))
                {
                    var inspAt = fqcOrder.GeneratedAt;
                    var fqcResult = CallDigiwin(() => _Erp.CreateFqcDataAsync(new CreateFqcDataRequest
                    {
                        FQCNO = "HWBA",
                        MfgOrderNo = order.MfgOrder.MfgOrderNo,
                        InspectType = "N",
                        NG_Flag = "N",
                        InspectDate = inspAt.ToString("yyyy/MM/dd"),
                        InspectTime = inspAt.ToString("HH:mm"),
                        InspectSampleQTY = FormatErpQty(fqcOrder.QualifiedQty),
                        OKQTY = FormatErpQty(fqcOrder.QualifiedQty),
                        InspectResult = fqcOrder.InspResult.ToString(CultureInfo.InvariantCulture),
                        InspectEmpNO = order.MfgOrder?.Dept?.ErpInnerUser,
                        OtherReason = "",
                        InspectHour = "0",
                        ConfirmEmpNO = "",
                        CheckStatus = "1"
                    }));
                    if (!fqcResult.Success || string.IsNullOrWhiteSpace(fqcResult.ReturnValue))
                        throw new BusinessException($"成品完工单【{orderLabel}】推送 ERP-FQC 失败：[{fqcResult.Code}] {fqcResult.Description}");

                    erpInspOrderNo = fqcResult.ReturnValue;
                    fqcOrder.ErpInspOrderNo = erpInspOrderNo;
                    _DbContext.SaveChanges();
                }

                erpInspByOrderId[order.ProdCpltOrderId] = erpInspOrderNo;
            }

            // 第二步：多明细一次推送完工入库

            var stockinRequest = new CreateWoStockinRequest
            {
                InStockType = "HWAA",
                InStockDate = DateTime.Now.ToString("yyyy/MM/dd"),
                dept = deptCode,
                EmpNO = orders[0].MfgOrder?.Dept?.ErpInnerUser,
                Remark = "MES成品入库"
            };

            for (var i = 0; i < orders.Count; i++)
            {
                var order = orders[i];
                stockinRequest.Details.Add(new WoStockinDetail
                {
                    SEQ = (i + 1).ToString(CultureInfo.InvariantCulture),
                    FQCNO = erpInspByOrderId[order.ProdCpltOrderId],
                    MfgOrderNo = order.MfgOrder.MfgOrderNo,
                    StorageZoneCode = order.StorageZone.StorageZoneCode,
                    BatchNo = order.BatchNo ?? "",
                    sfv06 = order.StorageCell == null ? "" : order.StorageCell.StorageCellName,
                    QTY = FormatErpQty(order.Qty),
                    ProductID = "",
                    Remark = order.Memo
                });
            }

            var stockinResult = CallDigiwin(() => _Erp.CreateWoStockinAsync(stockinRequest));
            if (!stockinResult.Success || string.IsNullOrWhiteSpace(stockinResult.ReturnValue))
                throw new BusinessException($"推送 ERP-完工入库失败：[{stockinResult.Code}] {stockinResult.Description}");

            var now = DateTime.Now;
            var erpStockInOrderNo = stockinResult.ReturnValue;
            foreach (var order in orders)
            {
                order.OrderStatus = (int)ProdCpltOrderStatus.Review;
                order.ReviewedBy = userId;
                order.ReviewedAt = now;
                order.ErpStockInOrderNo = erpStockInOrderNo;
            }
            _DbContext.SaveChanges();

            return erpStockInOrderNo;
        }

        private static string FormatErpQty(decimal qty) =>
            qty.ToString("0.####", CultureInfo.InvariantCulture);

        private static DigiwinCallResult<string> CallDigiwin(Func<Task<DigiwinCallResult<string>>> call)
        {
            try
            {
                return call().GetAwaiter().GetResult();
            }
            catch (DigiwinGatewayException ex)
            {
                throw new BusinessException(ex.Message, ex);
            }
        }

        public void UnCheckProdCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(id);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt == null) throw new BusinessException("当前成品完工单未审核");
                model.OrderStatus = (int)ProdCpltOrderStatus.Create;
                model.ReviewedBy = null;
                model.ReviewedAt = null;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProdCpltOrderDto GetProdCpltOrderByID(int id)
        {
            var query = from a in _DbContext.ProdCpltOrder.Include(m => m.StorageZone).Include(m => m.StorageCell).AsNoTracking()
                        join b in _DbContext.MfgOrder.Include(m => m.Dept).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                        from cu in cuGrp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                        from ru in ruGrp.DefaultIfEmpty()
                        where a.ProdCpltOrderId == id
                        select new ProdCpltOrderDto
                        {
                            ProdCpltOrderId = a.ProdCpltOrderId,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = b.MfgOrderNo,
                            ProductId = a.ProductId,
                            ProductCode = c.InventoryCode,
                            ProductName = c.InventoryName,
                            ProductModelNo = c.InventoryModelNo,
                            AreaId = a.AreaId,
                            AreaCode = d.AreaCode,
                            AreaName = d.AreaName,
                            StorageZoneId = a.StorageZoneId,
                            StorageZoneCode = a.StorageZone == null ? "" : a.StorageZone.StorageZoneCode,
                            StorageZoneName = a.StorageZone == null ? "" : a.StorageZone.StorageZoneName,
                            OrderDate = a.OrderDate,
                            OrderStatus = a.OrderStatus,
                            OrderNo = a.OrderNo,
                            StorageCellId = a.StorageCellId,
                            StorageCellName = a.StorageCell == null ? "" : a.StorageCell.StorageCellName,
                            Qty = a.Qty,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu != null ? cu.UserName : "",
                            CreatedAt = a.CreatedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = ru != null ? ru.UserName : "",
                            ReviewedAt = a.ReviewedAt,
                            Memo = a.Memo,
                            BatchNo = a.BatchNo,
                            IsDelete = a.IsDelete,
                            DeptCode = b.Dept.DeptCode,
                            DeptName = b.Dept.DeptName,
                            ErpStockInOrderNo = a.ErpStockInOrderNo
                        };

            var model = query.FirstOrDefault();
            if (model == null) throw new BusinessException("成品完工单不存在");

            var inspOrder = _DbContext.InspOrder.Where(m => m.SourceType == "ProdCpltOrder" && m.SourceId == id).FirstOrDefault();
            if (inspOrder != null)
            {
                model.ErpInspOrderNo = inspOrder.ErpInspOrderNo;
            }

            return model;
        }

        public QueryResult<ProdCpltOrderDto> GetProdCpltOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.ProdCpltOrder.Include(m => m.StorageZone).Include(m => m.StorageCell).AsNoTracking()
                        join x in _DbContext.InspOrder.AsNoTracking() on a.ProdCpltOrderId equals x.SourceId
                        join b in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                        from cu in cuGrp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                        from ru in ruGrp.DefaultIfEmpty()
                        where x.SourceType == "ProdCpltOrder" && !a.IsDelete
                        select new ProdCpltOrderDto
                        {
                            ProdCpltOrderId = a.ProdCpltOrderId,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = b.MfgOrderNo,
                            ProductId = a.ProductId,
                            ProductCode = c.InventoryCode,
                            ProductName = c.InventoryName,
                            AreaId = a.AreaId,
                            AreaCode = d.AreaCode,
                            AreaName = d.AreaName,
                            StorageZoneId = a.StorageZoneId,
                            StorageZoneCode = a.StorageZone == null ? "" : a.StorageZone.StorageZoneCode,
                            StorageZoneName = a.StorageZone == null ? "" : a.StorageZone.StorageZoneName,
                            OrderDate = a.OrderDate,
                            OrderStatus = a.OrderStatus,
                            OrderNo = a.OrderNo,
                            StorageCellId = a.StorageCellId,
                            StorageCellName = a.StorageCell == null ? "" : a.StorageCell.StorageCellName,
                            Qty = a.Qty,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu != null ? cu.UserName : "",
                            CreatedAt = a.CreatedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = ru != null ? ru.UserName : "",
                            ReviewedAt = a.ReviewedAt,
                            Memo = a.Memo,
                            BatchNo = a.BatchNo,
                            FqcOrderId = x.InspOrderId,
                            FqcUnQualifiedQty = x.Qty - x.QualifiedQty,
                            FqcOrderResult = x.InspResult,
                            FqcOrderStatus = x.InspOrderStatus,
                            ErpInspOrderNo = x.ErpInspOrderNo,
                            ErpStockInOrderNo = a.ErpStockInOrderNo
                        };

            if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
            {
                var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                    query = query.Where(m => areaIds.Contains(m.AreaId));
                }
            }

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region 生产报表

        public QueryResult<MfgOrderRateReportDto> GetMfgAttainmentRateReport(QueryCondition queryCondition)
        {
            return GetMfgOrderRateReportList(queryCondition);
        }

        public QueryResult<MfgOrderRateReportDto> GetMfgOnTimeRateReport(QueryCondition queryCondition)
        {
            return GetMfgOrderRateReportList(queryCondition);
        }

        private QueryResult<MfgOrderRateReportDto> GetMfgOrderRateReportList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MfgOrder.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            select new MfgOrderRateReportDto
                            {
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = a.MfgOrderNo,
                                ProdOrderNo = a.ProdOrderNo,
                                MfgOrderStatus = a.MfgOrderStatus,
                                ErpStatus = a.ErpStatus,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                AreaId = a.AreaId,
                                AreaCode = es == null ? "" : es.AreaCode,
                                AreaName = es == null ? "" : es.AreaName,
                                PlanQty = a.Qty,
                                PlanStartTime = a.PlanStartAt,
                                PlanEndTime = a.PlanEndAt
                            };

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                var pageResult = query.ToQueryResultByCondition(queryCondition);
                if (pageResult.Collection == null || pageResult.Collection.Count == 0)
                {
                    return pageResult;
                }

                var orderIds = pageResult.Collection.Select(o => o.MfgOrderId).ToList();
                var activeAsgmtStatus = (int)RcdStatus.Active;

                var workCenterNameByOrder = (
                    from wo in _DbContext.WorkOrder.AsNoTracking()
                    join asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on wo.WorkOrderId equals asgmt.WorkOrderId
                    join wc in _DbContext.WorkCenter.AsNoTracking() on asgmt.WorkCenterId equals wc.WorkCenterId
                    where orderIds.Contains(wo.MfgOrderId) && asgmt.RcdStatus == activeAsgmtStatus
                    select new { wo.MfgOrderId, wc.WorkCenterName }
                ).ToList()
                .GroupBy(x => x.MfgOrderId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(",", g.Select(x => x.WorkCenterName).Where(n => !string.IsNullOrEmpty(n)).Distinct())
                );

                var actualQtyByOrder = (
                    from wco in _DbContext.WorkCpltOrder.AsNoTracking()
                    join wo in _DbContext.WorkOrder.AsNoTracking() on wco.WorkOrderId equals wo.WorkOrderId
                    where orderIds.Contains(wo.MfgOrderId) && wco.ReviewedAt != null
                    group wco by wo.MfgOrderId into g
                    select new { MfgOrderId = g.Key, ActualQty = g.Sum(x => x.Qty) }
                ).ToDictionary(x => x.MfgOrderId, x => x.ActualQty);

                var onTimeQtyByOrder = (
                    from wco in _DbContext.WorkCpltOrder.AsNoTracking()
                    join wo in _DbContext.WorkOrder.AsNoTracking() on wco.WorkOrderId equals wo.WorkOrderId
                    join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                    where orderIds.Contains(mo.MfgOrderId)
                        && wco.CreatedAt >= mo.PlanStartAt
                        && wco.CreatedAt <= mo.PlanEndAt
                    group wco by mo.MfgOrderId into g
                    select new { MfgOrderId = g.Key, OnTimeQty = g.Sum(x => x.Qty) }
                ).ToDictionary(x => x.MfgOrderId, x => x.OnTimeQty);

                foreach (var item in pageResult.Collection)
                {
                    item.WorkCenterName = workCenterNameByOrder.TryGetValue(item.MfgOrderId, out var workCenterName)
                        ? workCenterName
                        : "";

                    item.ActualQty = actualQtyByOrder.TryGetValue(item.MfgOrderId, out var actualQty) ? actualQty : 0m;
                    item.AttainmentRate = item.PlanQty > 0
                        ? Math.Round(item.ActualQty / item.PlanQty * 100m, 2)
                        : 0m;

                    item.OnTimeQty = onTimeQtyByOrder.TryGetValue(item.MfgOrderId, out var onTimeQty) ? onTimeQty : 0m;
                    item.OnTimeRate = item.PlanQty > 0
                        ? Math.Round(item.OnTimeQty / item.PlanQty * 100m, 2)
                        : 0m;
                }

                return pageResult;
            }
            catch
            {
                throw;
            }
        }

        #endregion

        private void ValidateWorkOrderCenterForRun(int workOrderId, WorkOrder model)
        {
            var asgmt = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkCenter)
                .Where(m => m.WorkOrderId == workOrderId && m.RcdStatus == (int)RcdStatus.Active)
                .OrderByDescending(m => m.RcdTimestamp)
                .FirstOrDefault();
            if (asgmt == null)
                throw new BusinessException($"未指定生产中心，无法操作");

            if (_DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.InProcess && m.RcdStatus == (int)RcdStatus.Active))
            {
                var wo = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m =>
                    m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
                    m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.InProcess && m.RcdStatus == (int)RcdStatus.Active);
                throw new BusinessException($"【{asgmt.WorkCenter.WorkCenterName}】正在执行工单【{wo.WorkOrder.WorkOrderNo}】");
            }

            //if (_DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m =>
            //        m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
            //        m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.Suspended && m.RcdStatus == (int)RcdStatus.Active))
            //{
            //    var wo = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m =>
            //        m.WorkOrderId != workOrderId && m.WorkCenterId == asgmt.WorkCenterId &&
            //        m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.Suspended && m.RcdStatus == (int)RcdStatus.Active);
            //    throw new BusinessException($"【{asgmt.WorkCenter.WorkCenterName}】被工单【{wo.WorkOrder.WorkOrderNo}】占用");
            //}
        }

        /// <summary>
        /// 写入 WorkOrderOpRcd 并按操作类型同步 WorkOrderStatus。
        /// </summary>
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

        #region DownTime
        public void CreateDowntimeRcd(WorkCenterDowntimeRcdDto entity)
        {
            try
            {
                if (_DbContext.WorkCenterDowntimeRcd.Any(m => m.WorkCenterId == entity.WorkCenterId && m.ClosedBy == null))
                {
                    var IsScheduled = _DbContext.WorkCenterDowntimeRcd.First(m => m.WorkCenterId == entity.WorkCenterId && m.ClosedBy == null).IsScheduled;
                    throw new Exception("生产中心【" + _DbContext.WorkCenter.Find(entity.WorkCenterId).WorkCenterName + "】已处于【"
                        + (IsScheduled ? "计划内" : "计划外") + "】停线中");
                }
                var model = new WorkCenterDowntimeRcd()
                {
                    Id = 0,
                    CreatedBy = entity.CreatedBy,
                    DowntimeReason = entity.DowntimeReason ?? "",
                    BeginAt = entity.BeginAt,
                    IsScheduled = entity.IsScheduled,
                    Memo = entity.Memo ?? "",
                    WorkCenterId = entity.WorkCenterId,
                    ClosedBy = null,
                    EndAt = null
                };
                _DbContext.WorkCenterDowntimeRcd.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void CloseDowntimeRcd(WorkCenterDowntimeRcdDto entity)
        {
            try
            {
                var model = _DbContext.WorkCenterDowntimeRcd.Find(entity.Id);
                if (model == null || model.ClosedBy != null)
                {
                    throw new Exception("生产中心【" + _DbContext.WorkCenter.Find(entity.WorkCenterId).WorkCenterName + "】处于非停线状态");
                }
                model.ClosedBy = entity.ClosedBy;
                model.EndAt = entity.EndAt;
                model.DowntimeReason = entity.DowntimeReason ?? "";
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void DeleteDowntimeRcdById(int id)
        {
            try
            {
                var model = _DbContext.WorkCenterDowntimeRcd.Find(id);
                if (model == null)
                    throw new Exception("记录不存在");
                _DbContext.WorkCenterDowntimeRcd.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public WorkCenterDowntimeRcdDto GetDowntimeRcdById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkCenterDowntimeRcd.Include(m => m.WorkCenter).Include(m => m.ClosedByNavigation).Include(m => m.CreatedByNavigation)
                            where a.Id == id
                            select new WorkCenterDowntimeRcdDto()
                            {
                                Id = a.Id,
                                BeginAt = a.BeginAt,
                                ClosedBy = a.ClosedBy,
                                CloseUserName = a.ClosedByNavigation.UserName,
                                CreatedBy = a.CreatedBy,
                                CreateUserName = a.CreatedByNavigation.UserName,
                                DowntimeReason = a.DowntimeReason,
                                EndAt = a.EndAt,
                                IsScheduled = a.IsScheduled,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = a.WorkCenter.WorkCenterCode,
                                WorkCenterName = a.WorkCenter.WorkCenterName,
                                Memo = a.Memo
                            };
                return query.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public QueryResult<WorkCenterDowntimeRcdDto> GetDowntimeRcdList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.WorkCenterDowntimeRcd
                        .Include(m => m.WorkCenter)
                        .Include(m => m.WorkCenter.Area)
                        .Include(m => m.ClosedByNavigation)
                        .Include(m => m.CreatedByNavigation)
                        select new WorkCenterDowntimeRcdDto()
                        {
                            Id = a.Id,
                            BeginAt = a.BeginAt,
                            ClosedBy = a.ClosedBy,
                            CloseUserName = a.ClosedByNavigation.UserName,
                            CreatedBy = a.CreatedBy,
                            CreateUserName = a.CreatedByNavigation.UserName,
                            DowntimeReason = a.DowntimeReason,
                            EndAt = a.EndAt,
                            IsScheduled = a.IsScheduled,
                            SiteId = a.WorkCenter.Area.SiteId,
                            AreaId = a.WorkCenter.AreaId,
                            AreaCode = a.WorkCenter.Area.AreaCode,
                            AreaName = a.WorkCenter.Area.AreaName,
                            WorkCenterId = a.WorkCenterId,
                            WorkCenterCode = a.WorkCenter.WorkCenterCode,
                            WorkCenterName = a.WorkCenter.WorkCenterName,
                            Memo = a.Memo
                        };
            if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
            {
                var value = _HttpContext.HttpContext.Request.Headers["Site"].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    int siteId = Convert.ToInt32(value);
                    query = query.Where(m => m.SiteId == siteId);
                }
            }

            if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
            {
                var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                    query = query.Where(m => areaIds.Contains(m.AreaId));
                }
            }
            return query.ToQueryResultByCondition(queryCondition);
        }
        public List<WorkCenterDowntimeRcdDto> GetWorkCenterLastestDownTimeRcd(List<QueryFilter> filterCondition)
        {
            List<WorkCenterDowntimeRcdDto> list = new List<WorkCenterDowntimeRcdDto>();
            var query = from a in _DbContext.WorkCenterDowntimeRcd
                        .Include(m => m.WorkCenter)
                        .Include(m => m.WorkCenter.Area)
                        .Include(m => m.ClosedByNavigation)
                        .Include(m => m.CreatedByNavigation)
                        select new WorkCenterDowntimeRcdDto()
                        {
                            Id = a.Id,
                            BeginAt = a.BeginAt,
                            ClosedBy = a.ClosedBy,
                            CloseUserName = a.ClosedByNavigation.UserName,
                            CreatedBy = a.CreatedBy,
                            CreateUserName = a.CreatedByNavigation.UserName,
                            DowntimeReason = a.DowntimeReason,
                            EndAt = a.EndAt,
                            IsScheduled = a.IsScheduled,
                            SiteId = a.WorkCenter.Area.SiteId,
                            AreaId = a.WorkCenter.AreaId,
                            AreaCode = a.WorkCenter.Area.AreaCode,
                            AreaName = a.WorkCenter.Area.AreaName,
                            WorkCenterId = a.WorkCenterId,
                            WorkCenterCode = a.WorkCenter.WorkCenterCode,
                            WorkCenterName = a.WorkCenter.WorkCenterName,
                            Memo = a.Memo
                        };
            if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
            {
                var value = _HttpContext.HttpContext.Request.Headers["Site"].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    int siteId = Convert.ToInt32(value);
                    query = query.Where(m => m.SiteId == siteId);
                }
            }

            if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
            {
                var value = _HttpContext.HttpContext.Request.Headers["Area"].ToString();
                if (!string.IsNullOrEmpty(value))
                {
                    List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                    query = query.Where(m => areaIds.Contains(m.AreaId));
                }
            }

            if (filterCondition != null && filterCondition != null)
            {
                query = query.AddFilterCondition(filterCondition);
            }
            var groups = query.GroupBy(m => new { m.SiteId, m.AreaId, m.AreaCode, m.AreaName, m.WorkCenterId, m.WorkCenterCode, m.WorkCenterName }).ToList();
            foreach (var item in groups)
            {
                var data = item.OrderByDescending(m => m.BeginAt).FirstOrDefault();
                if (data != null)
                {
                    list.Add(new WorkCenterDowntimeRcdDto()
                    {
                        SiteId = item.Key.SiteId,
                        AreaId = item.Key.AreaId,
                        AreaCode = item.Key.AreaCode,
                        AreaName = item.Key.AreaName,
                        WorkCenterId = item.Key.WorkCenterId,
                        WorkCenterCode = item.Key.WorkCenterCode,
                        WorkCenterName = item.Key.WorkCenterName,
                        Id = data.Id,
                        BeginAt = data.BeginAt,
                        ClosedBy = data.ClosedBy,
                        CloseUserName = data.CloseUserName,
                        CreatedBy = data.CreatedBy,
                        CreateUserName = data.CreateUserName,
                        DowntimeReason = data.DowntimeReason,
                        EndAt = data.EndAt,
                        IsScheduled = data.IsScheduled
                    });
                }
            }
            return list;
        }
        #endregion
    }
}
