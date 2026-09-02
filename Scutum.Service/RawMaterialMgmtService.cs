using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 原材料管理服务
    /// </summary>
    public class RawMaterialMgmtService : IRawMaterialMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _HttpContext;

        public RawMaterialMgmtService(ScutumContext context, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _HttpContext = httpContext;
        }

        #region 枚举

        public List<EnumEntry<ConsumptionMode, int>> GetConsumptionModeList()
        {
            return EnumHelper.ConvertEnumToEntryList<ConsumptionMode, int>();
        }

        public List<EnumEntry<MaterialReciveStatus, int>> GetMaterialReciveStatusList()
        {
            return EnumHelper.ConvertEnumToEntryList<MaterialReciveStatus, int>();
        }

        #endregion

        #region MaterialRequirement 物料需求

        public int CreateMaterialRequirement(MaterialRequirementDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialRequirement
            {
                MfgOrderId = entity.MfgOrderId,
                InventoryId = entity.InventoryId,
                BatchNo = entity.BatchNo ?? "",
                RequestQty = entity.RequestQty,
                RequestBy = entity.RequestByUserID,
                RequestAt = entity.RequestAt == default ? DateTime.Now : entity.RequestAt,
                Memo = entity.Memo ?? "",
                IsRecived = entity.IsRecived
            };

            _DbContext.MaterialRequirement.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateMaterialRequirement(MaterialRequirementDto entity)
        {
            var model = _DbContext.MaterialRequirement.Find(entity.Id)
                ?? throw new BusinessException("未找到记录.");

            model.MfgOrderId = entity.MfgOrderId;
            model.InventoryId = entity.InventoryId;
            model.BatchNo = entity.BatchNo ?? "";
            model.RequestQty = entity.RequestQty;
            model.RequestBy = entity.RequestByUserID;
            model.IsRecived = entity.IsRecived;
            if (entity.RequestAt != default)
            {
                model.RequestAt = entity.RequestAt;
            }
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialRequirementByID(int id)
        {
            var model = _DbContext.MaterialRequirement.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.MaterialRequirement.Remove(model);
            _DbContext.SaveChanges();
        }

        public MaterialRequirementDto GetMaterialRequirementByID(int id)
        {
            return QueryMaterialRequirement().Where(r => r.Id == id).FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<MaterialRequirementDto> GetMaterialRequirementList(QueryCondition queryCondition)
        {
            return QueryMaterialRequirement().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<MaterialRequirementDto> QueryMaterialRequirement()
        {
            return from r in _DbContext.MaterialRequirement.AsNoTracking()
                   join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                   join inv in _DbContext.Inventory.AsNoTracking().Include(m => m.MainUnit) on r.InventoryId equals inv.InventoryId
                   join u in _DbContext.User.AsNoTracking() on r.RequestBy equals u.UserId into userGroup
                   from u in userGroup.DefaultIfEmpty()
                   select new MaterialRequirementDto
                   {
                       Id = r.Id,
                       MfgOrderId = r.MfgOrderId,
                       MfgOrderNo = mo.MfgOrderNo,
                       InventoryId = r.InventoryId,
                       InventoryCode = inv.InventoryCode,
                       InventoryName = inv.InventoryName,
                       InventoryUnitId = inv.MainUnitId,
                       InventoryUnitName = inv.MainUnit.UnitName,
                       BatchNo = r.BatchNo,
                       RequestQty = r.RequestQty,
                       RequestAt = r.RequestAt,
                       RequestByUserID = r.RequestBy,
                       RequestByUserName = u != null ? u.UserName : "",
                       Memo = r.Memo,
                       IsRecived = r.IsRecived,
                       RequestNo = r.RequestNo,
                       RequestBiz = r.RequestBiz
                   };
        }

        #endregion

        #region 收料

        public QueryResult<MfgOrderMaterialReciveDto> GetMaterialReciveMfgOrderList(QueryCondition queryCondition)
        {
            try
            {
                var NoRecived = (int)Core.MaterialReciveStatus.NoRecived;
                var PartRecived = (int)Core.MaterialReciveStatus.PartRecived;
                var Recived = (int)Core.MaterialReciveStatus.Recived;
                var ErpClosed = (int)Core.ErpOrderStatus.Closed;

                var statusFilter = queryCondition?.FilterConditions?
                    .FirstOrDefault(f => f.FieldName == nameof(MfgOrderMaterialReciveDto.MaterialReciveStatus));

                var mfgOrderQuery = _DbContext.MfgOrder.Where(m => m.ErpStatus != ErpClosed).AsNoTracking().AsQueryable();
                if (statusFilter?.FieldValues != null && statusFilter.FieldValues.Count > 0)
                {
                    mfgOrderQuery = ApplyMaterialReciveStatusFilter(
                        mfgOrderQuery, statusFilter, NoRecived, PartRecived, Recived);
                }

                var query = from a in mfgOrderQuery
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                            join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                            join dep in _DbContext.Department.AsNoTracking() on a.DeptId equals dep.DeptId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId
                            join f in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals f.UnitId
                            select new MfgOrderMaterialReciveDto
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
                                MaterialReciveStatus = (_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && m.IsRecived)
                                 && _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived)) ? PartRecived : (
                                 !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived) ? Recived : NoRecived
                                 )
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

                var effectiveCondition = queryCondition ?? new QueryCondition();
                if (statusFilter != null && queryCondition?.FilterConditions != null)
                {
                    effectiveCondition = new QueryCondition
                    {
                        FilterConditions = queryCondition.FilterConditions
                            .Where(f => f.FieldName != nameof(MfgOrderMaterialReciveDto.MaterialReciveStatus))
                            .ToList(),
                        SortConditions = queryCondition.SortConditions,
                        PageCondition = queryCondition.PageCondition
                    };
                }

                var result = query.ToQueryResultByCondition(effectiveCondition);
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private IQueryable<MfgOrder> ApplyMaterialReciveStatusFilter(
            IQueryable<MfgOrder> query,
            QueryFilter statusFilter,
            int noRecived,
            int partRecived,
            int recived)
        {
            var statusValues = statusFilter.Operator == QueryFilterOperator.Or
                ? statusFilter.FieldValues.Select(v => Convert.ToInt32(v)).ToList()
                : new List<int> { Convert.ToInt32(statusFilter.FieldValues.First()) };

            if (statusFilter.Operator == QueryFilterOperator.DoesNotEqual)
            {
                var status = statusValues[0];
                if (status == noRecived)
                {
                    return query.Where(a =>
                        !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived)
                        || _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && m.IsRecived));
                }

                if (status == partRecived)
                {
                    return query.Where(a =>
                        !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && m.IsRecived)
                        || !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived));
                }

                if (status == recived)
                {
                    return query.Where(a =>
                        _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived));
                }

                return query;
            }

            return query.Where(a =>
                (statusValues.Contains(noRecived)
                    && _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived)
                    && !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && m.IsRecived))
                || (statusValues.Contains(partRecived)
                    && _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && m.IsRecived)
                    && _DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived))
                || (statusValues.Contains(recived)
                    && !_DbContext.MaterialRequirement.Any(m => m.MfgOrderId == a.MfgOrderId && !m.IsRecived)));
        }

        public void ConfirmMaterialRecive(List<MaterialRequirementDto> entities, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var list = new List<MaterialRecive>();
                    foreach (var entity in entities)
                    {
                        var materialRequirement = _DbContext.MaterialRequirement.Find(entity.Id);
                        if (materialRequirement == null)
                        {
                            throw new BusinessException("未找到记录.");
                        }
                        materialRequirement.IsRecived = true;
                        _DbContext.SaveChanges();

                        list.Add(new MaterialRecive
                        {
                            MfgOrderId = entity.MfgOrderId,
                            InventoryId = entity.InventoryId,
                            BatchNo = entity.BatchNo ?? "",
                            ReceivedQty = entity.RequestQty,
                            ReceivedBy = userId,
                            ReceivedAt = DateTime.Now,
                            Memo = entity.Memo ?? ""
                        });

                    }
                    if (list.Count > 0)
                    {
                        _DbContext.MaterialRecive.AddRange(list);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int CreateMaterialRecive(MaterialReciveDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialRecive
            {
                MfgOrderId = entity.MfgOrderId,
                InventoryId = entity.InventoryId,
                BatchNo = entity.BatchNo ?? "",
                ReceivedQty = entity.ReceivedQty,
                ReceivedBy = entity.ReceivedByUserID,
                ReceivedAt = entity.ReceivedAt == default ? DateTime.Now : entity.ReceivedAt,
                Memo = entity.Memo ?? ""
            };

            _DbContext.MaterialRecive.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateMaterialRecive(MaterialReciveDto entity)
        {
            var model = _DbContext.MaterialRecive.Find(entity.Id)
                ?? throw new BusinessException("未找到记录.");

            model.MfgOrderId = entity.MfgOrderId;
            model.InventoryId = entity.InventoryId;
            model.BatchNo = entity.BatchNo ?? "";
            model.ReceivedQty = entity.ReceivedQty;
            model.ReceivedBy = entity.ReceivedByUserID;
            if (entity.ReceivedAt != default)
            {
                model.ReceivedAt = entity.ReceivedAt;
            }
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialReciveByID(int id)
        {
            var model = _DbContext.MaterialRecive.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.MaterialRecive.Remove(model);
            _DbContext.SaveChanges();
        }

        public MaterialReciveDto GetMaterialReciveByID(int id)
        {
            return QueryMaterialRecive().Where(r => r.Id == id).FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<MaterialReciveDto> GetMaterialReciveList(QueryCondition queryCondition)
        {
            return QueryMaterialRecive().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<MaterialReciveDto> QueryMaterialRecive()
        {
            return from r in _DbContext.MaterialRecive.AsNoTracking()
                   join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                   join inv in _DbContext.Inventory.AsNoTracking().Include(m => m.MainUnit) on r.InventoryId equals inv.InventoryId
                   join u in _DbContext.User.AsNoTracking() on r.ReceivedBy equals u.UserId into userGroup
                   from u in userGroup.DefaultIfEmpty()
                   select new MaterialReciveDto
                   {
                       Id = r.Id,
                       MfgOrderId = r.MfgOrderId,
                       MfgOrderNo = mo.MfgOrderNo,
                       InventoryId = r.InventoryId,
                       InventoryCode = inv.InventoryCode,
                       InventoryName = inv.InventoryName,
                       InventoryUnitId = inv.MainUnitId,
                       InventoryUnitName = inv.MainUnit.UnitName,
                       BatchNo = r.BatchNo,
                       ReceivedQty = r.ReceivedQty,
                       ReceivedAt = r.ReceivedAt,
                       ReceivedByUserID = r.ReceivedBy,
                       ReceivedByUserName = u != null ? u.UserName : "",
                       Memo = r.Memo
                   };
        }

        #endregion

        #region 耗料

        public int CreateMaterialConsumption(MaterialConsumptionDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialConsumption
            {
                MfgOrderId = entity.MfgOrderId,
                InventoryId = entity.InventoryId,
                BatchNo = entity.BatchNo ?? "",
                ConsumedQty = entity.ConsumedQty,
                ConsumptionMode = entity.ConsumptionMode,
                ConsumedBy = entity.ConsumedByUserID,
                ConsumedAt = entity.ConsumedAt == default ? DateTime.Now : entity.ConsumedAt,
                Memo = entity.Memo ?? ""
            };

            _DbContext.MaterialConsumption.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateMaterialConsumption(MaterialConsumptionDto entity)
        {
            var model = _DbContext.MaterialConsumption.Find(entity.Id)
                ?? throw new BusinessException("未找到记录.");

            model.MfgOrderId = entity.MfgOrderId;
            model.InventoryId = entity.InventoryId;
            model.BatchNo = entity.BatchNo ?? "";
            model.ConsumedQty = entity.ConsumedQty;
            model.ConsumptionMode = entity.ConsumptionMode;
            model.ConsumedBy = entity.ConsumedByUserID;
            if (entity.ConsumedAt != default)
            {
                model.ConsumedAt = entity.ConsumedAt;
            }
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialConsumptionByID(int id)
        {
            var model = _DbContext.MaterialConsumption.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.MaterialConsumption.Remove(model);
            _DbContext.SaveChanges();
        }

        public MaterialConsumptionDto GetMaterialConsumptionByID(int id)
        {
            return QueryMaterialConsumption().Where(r => r.Id == id).FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<MaterialConsumptionDto> GetMaterialConsumptionList(QueryCondition queryCondition)
        {
            return QueryMaterialConsumption().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<MaterialConsumptionDto> QueryMaterialConsumption()
        {
            return from r in _DbContext.MaterialConsumption.AsNoTracking()
                   join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                   join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                   join u in _DbContext.User.AsNoTracking() on r.ConsumedBy equals u.UserId into userGroup
                   from u in userGroup.DefaultIfEmpty()
                   select new MaterialConsumptionDto
                   {
                       Id = r.Id,
                       MfgOrderId = r.MfgOrderId,
                       MfgOrderNo = mo.MfgOrderNo,
                       InventoryId = r.InventoryId,
                       InventoryCode = inv.InventoryCode,
                       InventoryName = inv.InventoryName,
                       BatchNo = r.BatchNo,
                       ConsumedQty = r.ConsumedQty,
                       ConsumptionMode = r.ConsumptionMode,
                       ConsumedAt = r.ConsumedAt,
                       ConsumedByUserID = r.ConsumedBy,
                       ConsumedByUserName = u != null ? u.UserName : "",
                       Memo = r.Memo
                   };
        }

        #endregion

        #region 退料

        public int CreateMaterialReturn(MaterialReturnDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialReturn
            {
                MfgOrderId = entity.MfgOrderId,
                InventoryId = entity.InventoryId,
                BatchNo = entity.BatchNo ?? "",
                ReturnQty = entity.ReturnQty,
                ReturnReason = entity.ReturnReason ?? "",
                ReturnedBy = entity.ReturnByUserID,
                ReturnedAt = entity.ReturnAt == default ? DateTime.Now : entity.ReturnAt
            };

            _DbContext.MaterialReturn.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateMaterialReturn(MaterialReturnDto entity)
        {
            var model = _DbContext.MaterialReturn.Find(entity.Id)
                ?? throw new BusinessException("未找到记录.");

            model.MfgOrderId = entity.MfgOrderId;
            model.InventoryId = entity.InventoryId;
            model.BatchNo = entity.BatchNo ?? "";
            model.ReturnQty = entity.ReturnQty;
            model.ReturnReason = entity.ReturnReason ?? "";
            model.ReturnedBy = entity.ReturnByUserID;
            if (entity.ReturnAt != default)
            {
                model.ReturnedAt = entity.ReturnAt;
            }
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialReturnByID(int id)
        {
            var model = _DbContext.MaterialReturn.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.MaterialReturn.Remove(model);
            _DbContext.SaveChanges();
        }

        public MaterialReturnDto GetMaterialReturnByID(int id)
        {
            return QueryMaterialReturn().Where(r => r.Id == id).FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<MaterialReturnDto> GetMaterialReturnList(QueryCondition queryCondition)
        {
            return QueryMaterialReturn().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<MaterialReturnDto> QueryMaterialReturn()
        {
            return from r in _DbContext.MaterialReturn.AsNoTracking()
                   join mo in _DbContext.MfgOrder.AsNoTracking() on r.MfgOrderId equals mo.MfgOrderId
                   join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                   join u in _DbContext.User.AsNoTracking() on r.ReturnedBy equals u.UserId into userGroup
                   from u in userGroup.DefaultIfEmpty()
                   select new MaterialReturnDto
                   {
                       Id = r.Id,
                       MfgOrderId = r.MfgOrderId,
                       MfgOrderNo = mo.MfgOrderNo,
                       InventoryId = r.InventoryId,
                       InventoryCode = inv.InventoryCode,
                       InventoryName = inv.InventoryName,
                       BatchNo = r.BatchNo,
                       ReturnQty = r.ReturnQty,
                       ReturnReason = r.ReturnReason,
                       ReturnAt = r.ReturnedAt,
                       ReturnByUserID = r.ReturnedBy,
                       ReturnByUserName = u != null ? u.UserName : ""
                   };
        }

        #endregion

        #region OnsiteCurrentStock 现场当前库存

        public int CreateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new OnsiteCurrentStock()
            {
                OnsiteCurrentStockId = 0,
                MaterialId = entity.MaterialId,
                StorageZoneId = entity.StorageZoneId,
                StorageUnitId = entity.StorageUnitId,
                StorageCellId = entity.StorageCellId,
                BatchNo = entity.BatchNo ?? "",
                Qty = entity.Qty
            };

            _DbContext.OnsiteCurrentStock.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.OnsiteCurrentStockId;
        }

        public void UpdateOnsiteCurrentStock(OnsiteCurrentStockDto entity)
        {
            var model = _DbContext.OnsiteCurrentStock.Find(entity.OnsiteCurrentStockId)
                ?? throw new BusinessException("未找到记录.");

            model.MaterialId = entity.MaterialId;
            model.StorageZoneId = entity.StorageZoneId;
            model.StorageUnitId = entity.StorageUnitId;
            model.StorageCellId = entity.StorageCellId;
            model.BatchNo = entity.BatchNo ?? "";
            model.Qty = entity.Qty;
            _DbContext.SaveChanges();
        }

        public void DeleteOnsiteCurrentStockByID(int id)
        {
            var model = _DbContext.OnsiteCurrentStock.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.OnsiteCurrentStock.Remove(model);
            _DbContext.SaveChanges();
        }

        public OnsiteCurrentStockDto GetOnsiteCurrentStockByID(int id)
        {
            var query = from p in _DbContext.OnsiteCurrentStock.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        where p.OnsiteCurrentStockId == id
                        select new OnsiteCurrentStockDto
                        {
                            OnsiteCurrentStockId = p.OnsiteCurrentStockId,
                            MaterialId = p.MaterialId,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<OnsiteCurrentStockDto> GetOnsiteCurrentStockList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.OnsiteCurrentStock.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        select new OnsiteCurrentStockDto
                        {
                            OnsiteCurrentStockId = p.OnsiteCurrentStockId,
                            MaterialId = p.MaterialId,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region OnsiteStockRecord 现场库存记录

        public int CreateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new OnsiteStockRecord()
            {
                OnsiteStockRecordId = 0,
                OnsiteStockBizType = entity.OnsiteStockBizType,
                StorageZoneId = entity.StorageZoneId,
                StorageUnitId = entity.StorageUnitId,
                StorageCellId = entity.StorageCellId,
                MaterialId = entity.MaterialId,
                BatchNo = entity.BatchNo ?? "",
                Qty = entity.Qty,
                OpUserId = entity.OpUserId,
                OpDateTime = entity.OpDateTime,
                Memo = entity.Memo ?? ""
            };

            _DbContext.OnsiteStockRecord.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.OnsiteStockRecordId;
        }

        public void UpdateOnsiteStockRecord(OnsiteStockRecordDto entity)
        {
            var model = _DbContext.OnsiteStockRecord.Find(entity.OnsiteStockRecordId)
                ?? throw new BusinessException("未找到记录.");

            model.OnsiteStockBizType = entity.OnsiteStockBizType;
            model.StorageZoneId = entity.StorageZoneId;
            model.StorageUnitId = entity.StorageUnitId;
            model.StorageCellId = entity.StorageCellId;
            model.MaterialId = entity.MaterialId;
            model.BatchNo = entity.BatchNo ?? "";
            model.Qty = entity.Qty;
            model.OpUserId = entity.OpUserId;
            model.OpDateTime = entity.OpDateTime;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteOnsiteStockRecordByID(int id)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = _DbContext.OnsiteStockRecord.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.OnsiteStockRecord.Remove(model);
            _DbContext.SaveChanges();
            ts.Commit();
        }

        public OnsiteStockRecordDto GetOnsiteStockRecordByID(int id)
        {
            var query = from p in _DbContext.OnsiteStockRecord.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        join u in _DbContext.User.AsNoTracking() on p.OpUserId equals u.UserId into userGroup
                        from u in userGroup.DefaultIfEmpty()
                        where p.OnsiteStockRecordId == id
                        select new OnsiteStockRecordDto
                        {
                            OnsiteStockRecordId = p.OnsiteStockRecordId,
                            OnsiteStockBizType = p.OnsiteStockBizType,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            MaterialId = p.MaterialId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            OpUserId = p.OpUserId,
                            OpDateTime = p.OpDateTime,
                            Memo = p.Memo,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                            OpUserName = u != null ? u.UserName : ""
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<OnsiteStockRecordDto> GetOnsiteStockRecordList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.OnsiteStockRecord.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        join u in _DbContext.User.AsNoTracking() on p.OpUserId equals u.UserId into userGroup
                        from u in userGroup.DefaultIfEmpty()
                        select new OnsiteStockRecordDto
                        {
                            OnsiteStockRecordId = p.OnsiteStockRecordId,
                            OnsiteStockBizType = p.OnsiteStockBizType,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            MaterialId = p.MaterialId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            OpUserId = p.OpUserId,
                            OpDateTime = p.OpDateTime,
                            Memo = p.Memo,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                            OpUserName = u != null ? u.UserName : ""
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region OnsiteStorageMateriaDef 现场存储物料定义

        public int CreateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new OnsiteStorageMateriaDef()
            {
                Id = 0,
                StorageZoneId = entity.StorageZoneId,
                StorageUnitId = entity.StorageUnitId,
                StorageCellId = entity.StorageCellId,
                MaterialId = entity.MaterialId,
                MaxQty = entity.MaxQty
            };

            _DbContext.OnsiteStorageMateriaDef.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateOnsiteStorageMateriaDef(OnsiteStorageMateriaDefDto entity)
        {
            var model = _DbContext.OnsiteStorageMateriaDef.Find(entity.Id)
                ?? throw new BusinessException("未找到记录.");

            model.StorageZoneId = entity.StorageZoneId;
            model.StorageUnitId = entity.StorageUnitId;
            model.StorageCellId = entity.StorageCellId;
            model.MaterialId = entity.MaterialId;
            model.MaxQty = entity.MaxQty;
            _DbContext.SaveChanges();
        }

        public void DeleteOnsiteStorageMateriaDefByID(int id)
        {
            var model = _DbContext.OnsiteStorageMateriaDef.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.OnsiteStorageMateriaDef.Remove(model);
            _DbContext.SaveChanges();
        }

        public OnsiteStorageMateriaDefDto GetOnsiteStorageMateriaDefByID(int id)
        {
            var query = from p in _DbContext.OnsiteStorageMateriaDef.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        where p.Id == id
                        select new OnsiteStorageMateriaDefDto
                        {
                            Id = p.Id,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            MaterialId = p.MaterialId,
                            MaxQty = p.MaxQty,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<OnsiteStorageMateriaDefDto> GetOnsiteStorageMateriaDefList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.OnsiteStorageMateriaDef.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join sz in _DbContext.StorageZone.AsNoTracking() on p.StorageZoneId equals sz.StorageZoneId
                        join su in _DbContext.StorageUnit.AsNoTracking() on p.StorageUnitId equals su.StorageUnitId
                        join sc in _DbContext.StorageCell.AsNoTracking() on p.StorageCellId equals sc.StorageCellId
                        select new OnsiteStorageMateriaDefDto
                        {
                            Id = p.Id,
                            StorageZoneId = p.StorageZoneId,
                            StorageUnitId = p.StorageUnitId,
                            StorageCellId = p.StorageCellId,
                            MaterialId = p.MaterialId,
                            MaxQty = p.MaxQty,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                            StorageZoneCode = sz.StorageZoneCode,
                            StorageZoneName = sz.StorageZoneName,
                            StorageUnitCode = su.StorageUnitName,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region OnsiteStorageZone 现场存储区域

        public int CreateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new OnsiteStorageZone()
            {
                OnsiteStorageZoneId = 0,
                StorageZoneId = entity.StorageZoneId,
                IsShared = entity.IsShared,
                WorkCenterId = entity.WorkCenterId
            };

            _DbContext.OnsiteStorageZone.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.OnsiteStorageZoneId;
        }

        public void UpdateOnsiteStorageZone(OnsiteStorageZoneDto entity)
        {
            var model = _DbContext.OnsiteStorageZone.Find(entity.OnsiteStorageZoneId)
                ?? throw new BusinessException("未找到记录.");

            model.StorageZoneId = entity.StorageZoneId;
            model.IsShared = entity.IsShared;
            model.WorkCenterId = entity.WorkCenterId;
            _DbContext.SaveChanges();
        }

        public void DeleteOnsiteStorageZoneByID(int id)
        {
            var model = _DbContext.OnsiteStorageZone.Find(id)
                ?? throw new BusinessException("未找到记录.");

            _DbContext.OnsiteStorageZone.Remove(model);
            _DbContext.SaveChanges();
        }

        public OnsiteStorageZoneDto GetOnsiteStorageZoneByID(int id)
        {
            var model = _DbContext.OnsiteStorageZone.AsNoTracking().FirstOrDefault(a => a.OnsiteStorageZoneId == id)
                ?? throw new BusinessException("未找到记录.");

            return new OnsiteStorageZoneDto
            {
                OnsiteStorageZoneId = model.OnsiteStorageZoneId,
                StorageZoneId = model.StorageZoneId,
                IsShared = model.IsShared,
                WorkCenterId = model.WorkCenterId
            };
        }

        public QueryResult<OnsiteStorageZoneDto> GetOnsiteStorageZoneList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.OnsiteStorageZone.AsNoTracking()
                        select new OnsiteStorageZoneDto
                        {
                            OnsiteStorageZoneId = p.OnsiteStorageZoneId,
                            StorageZoneId = p.StorageZoneId,
                            IsShared = p.IsShared,
                            WorkCenterId = p.WorkCenterId
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion
    }
}
