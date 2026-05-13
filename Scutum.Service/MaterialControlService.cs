using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Models;
using Scutum.Data.Dtos;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    /// <summary>
    /// 物料控制服务
    /// </summary>
    public class MaterialControlService : IMaterialControlService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public MaterialControlService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        #region MaterialReq 物料需求

        public int CreateMaterialReq(MaterialReqDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialReq()
            {
                MaterialReqId = 0,
                WorkCenterId = entity.WorkCenterId,
                MfgOrderId = entity.MfgOrderId
            };

            if (entity.MaterialReqDetail != null && entity.MaterialReqDetail.Count > 0)
            {
                foreach (var item in entity.MaterialReqDetail)
                {
                    model.MaterialReqDetail.Add(new MaterialReqDetail()
                    {
                        MaterialReqDetailId = 0,
                        MaterialReqId = model.MaterialReqId,
                        WorkOrderId = item.WorkOrderId,
                        MaterialId = item.MaterialId,
                        BatchNo = item.BatchNo ?? "",
                        Qty = item.Qty,
                        Memo = item.Memo ?? ""
                    });
                }
            }

            _DbContext.MaterialReq.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.MaterialReqId;
        }

        public void UpdateMaterialReq(MaterialReqDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = _DbContext.MaterialReq
                .Include(a => a.MaterialReqDetail)
                .FirstOrDefault(a => a.MaterialReqId == entity.MaterialReqId)
                ?? throw new BusinessException("Service.MaterialReq_RecordNotExist");

            model.WorkCenterId = entity.WorkCenterId;
            model.MfgOrderId = entity.MfgOrderId;
            _DbContext.SaveChanges();

            foreach (var itemOld in model.MaterialReqDetail)
            {
                if (!entity.MaterialReqDetail.Any(m => m.MaterialReqDetailId == itemOld.MaterialReqDetailId))
                {
                    _DbContext.MaterialReqDetail.Remove(itemOld);
                }
            }
            _DbContext.SaveChanges();

            if (entity.MaterialReqDetail != null && entity.MaterialReqDetail.Count > 0)
            {
                foreach (var item in entity.MaterialReqDetail)
                {
                    var reqDetail = model.MaterialReqDetail.FirstOrDefault(m => m.MaterialReqDetailId == item.MaterialReqDetailId);
                    if (reqDetail == null)
                    {
                        var reqDetailModel = new MaterialReqDetail()
                        {
                            MaterialReqDetailId = 0,
                            MaterialReqId = model.MaterialReqId,
                            WorkOrderId = item.WorkOrderId,
                            MaterialId = item.MaterialId,
                            BatchNo = item.BatchNo ?? "",
                            Qty = item.Qty,
                            Memo = item.Memo ?? ""
                        };
                        model.MaterialReqDetail.Add(reqDetailModel);
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        reqDetail.WorkOrderId = item.WorkOrderId;
                        reqDetail.MaterialId = item.MaterialId;
                        reqDetail.BatchNo = item.BatchNo;
                        reqDetail.Qty = item.Qty;
                        reqDetail.Memo = item.Memo;
                        _DbContext.SaveChanges();
                    }
                }
            }

            ts.Commit();
        }

        public void DeleteMaterialReqByID(int id)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = _DbContext.MaterialReq.Find(id)
                ?? throw new BusinessException("Service.MaterialReq_RecordNotExist");

            // 删除相关的明细
            _DbContext.MaterialReqDetail.RemoveRange(_DbContext.MaterialReqDetail.Where(a => a.MaterialReqId == id));
            _DbContext.SaveChanges();

            _DbContext.MaterialReq.Remove(model);
            _DbContext.SaveChanges();
            ts.Commit();
        }

        public MaterialReqDto GetMaterialReqByID(int id)
        {
            var query = from a in _DbContext.MaterialReq.AsNoTracking()
                        join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                        join c in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals c.MfgOrderId
                        where a.MaterialReqId == id
                        select new MaterialReqDto
                        {
                            MaterialReqId = a.MaterialReqId,
                            WorkCenterId = a.WorkCenterId,
                            WorkCenterCode = b.WorkCenterCode,
                            WorkCenterName = b.WorkCenterName,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = c.MfgOrderNo,
                            MaterialReqDetail = (from aa in _DbContext.MaterialReqDetail.AsNoTracking()
                                                 join ab in _DbContext.Inventory.AsNoTracking() on aa.MaterialId equals ab.InventoryId
                                                 join ac in _DbContext.WorkOrder.AsNoTracking() on aa.WorkOrderId equals ac.WorkOrderId
                                                 where aa.MaterialReqId == a.MaterialReqId
                                                 select new MaterialReqDetailDto
                                                 {
                                                     MaterialReqDetailId = aa.MaterialReqDetailId,
                                                     MaterialReqId = aa.MaterialReqId,
                                                     WorkOrderId = aa.WorkOrderId,
                                                     WorkOrderNo = ac.WorkOrderNo,
                                                     MaterialId = aa.MaterialId,
                                                     MaterialCode = ab.InventoryCode,
                                                     MaterialName = ab.InventoryName,
                                                     BatchNo = aa.BatchNo,
                                                     Qty = aa.Qty,
                                                     Memo = aa.Memo,
                                                 }).ToList(),
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("Service.MaterialReq_RecordNotExist");
        }

        public QueryResult<MaterialReqDto> GetMaterialReqList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.MaterialReq.AsNoTracking()
                        join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                        join c in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals c.MfgOrderId
                        select new MaterialReqDto
                        {
                            MaterialReqId = a.MaterialReqId,
                            WorkCenterId = a.WorkCenterId,
                            WorkCenterCode = b.WorkCenterCode,
                            WorkCenterName = b.WorkCenterName,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = c.MfgOrderNo,
                            MaterialReqDetail = (from aa in _DbContext.MaterialReqDetail.AsNoTracking()
                                                 join ab in _DbContext.Inventory.AsNoTracking() on aa.MaterialId equals ab.InventoryId
                                                 join ac in _DbContext.WorkOrder.AsNoTracking() on aa.WorkOrderId equals ac.WorkOrderId
                                                 where aa.MaterialReqId == a.MaterialReqId
                                                 select new MaterialReqDetailDto
                                                 {
                                                     MaterialReqDetailId = aa.MaterialReqDetailId,
                                                     MaterialReqId = aa.MaterialReqId,
                                                     WorkOrderId = aa.WorkOrderId,
                                                     WorkOrderNo = ac.WorkOrderNo,
                                                     MaterialId = aa.MaterialId,
                                                     MaterialCode = ab.InventoryCode,
                                                     MaterialName = ab.InventoryName,
                                                     BatchNo = aa.BatchNo,
                                                     Qty = aa.Qty,
                                                     Memo = aa.Memo,
                                                 }).ToList(),
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region MaterialReqDetail 物料需求明细

        public int CreateMaterialReqDetail(MaterialReqDetailDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialReqDetail()
            {
                MaterialReqDetailId = 0,
                MaterialReqId = entity.MaterialReqId,
                WorkOrderId = entity.WorkOrderId,
                MaterialId = entity.MaterialId,
                BatchNo = entity.BatchNo ?? "",
                Qty = entity.Qty,
                Memo = entity.Memo ?? ""
            };

            _DbContext.MaterialReqDetail.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.MaterialReqDetailId;
        }

        public void UpdateMaterialReqDetail(MaterialReqDetailDto entity)
        {
            var model = _DbContext.MaterialReqDetail.Find(entity.MaterialReqDetailId)
                ?? throw new BusinessException("Service.MaterialReqDetail_RecordNotExist");

            model.MaterialReqId = entity.MaterialReqId;
            model.WorkOrderId = entity.WorkOrderId;
            model.MaterialId = entity.MaterialId;
            model.BatchNo = entity.BatchNo ?? "";
            model.Qty = entity.Qty;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialReqDetailByID(int id)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = _DbContext.MaterialReqDetail.Find(id)
                ?? throw new BusinessException("Service.MaterialReqDetail_RecordNotExist");

            // 删除相关的关联记录
            _DbContext.MaterialReqToOsr.RemoveRange(_DbContext.MaterialReqToOsr.Where(a => a.MaterialReqDetailId == id));
            _DbContext.SaveChanges();

            _DbContext.MaterialReqDetail.Remove(model);
            _DbContext.SaveChanges();
            ts.Commit();
        }

        public MaterialReqDetailDto GetMaterialReqDetailByID(int id)
        {
            var query = from p in _DbContext.MaterialReqDetail.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join wo in _DbContext.WorkOrder.AsNoTracking() on p.WorkOrderId equals wo.WorkOrderId
                        where p.MaterialReqDetailId == id
                        select new MaterialReqDetailDto
                        {
                            MaterialReqDetailId = p.MaterialReqDetailId,
                            MaterialReqId = p.MaterialReqId,
                            WorkOrderId = p.WorkOrderId,
                            MaterialId = p.MaterialId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            Memo = p.Memo,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("Service.MaterialReqDetail_RecordNotExist");
        }

        public QueryResult<MaterialReqDetailDto> GetMaterialReqDetailList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.MaterialReqDetail.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join wo in _DbContext.WorkOrder.AsNoTracking() on p.WorkOrderId equals wo.WorkOrderId
                        select new MaterialReqDetailDto
                        {
                            MaterialReqDetailId = p.MaterialReqDetailId,
                            MaterialReqId = p.MaterialReqId,
                            WorkOrderId = p.WorkOrderId,
                            MaterialId = p.MaterialId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            Memo = p.Memo,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        public QueryResult<MaterialReqDetailDto> GetMaterialReqDetailListByMaterialReqId(int materialReqId)
        {
            var query = from p in _DbContext.MaterialReqDetail.AsNoTracking()
                        join m in _DbContext.Inventory.AsNoTracking() on p.MaterialId equals m.InventoryId
                        join wo in _DbContext.WorkOrder.AsNoTracking() on p.WorkOrderId equals wo.WorkOrderId
                        where p.MaterialReqId == materialReqId
                        select new MaterialReqDetailDto
                        {
                            MaterialReqDetailId = p.MaterialReqDetailId,
                            MaterialReqId = p.MaterialReqId,
                            WorkOrderId = p.WorkOrderId,
                            MaterialId = p.MaterialId,
                            BatchNo = p.BatchNo,
                            Qty = p.Qty,
                            Memo = p.Memo,
                            MaterialCode = m.InventoryCode,
                            MaterialName = m.InventoryName,
                        };

            return query.ToQueryResultByCondition(new QueryCondition());
        }

        #endregion

        #region MaterialReqToOsr 物料需求与现场库存记录关联

        public int CreateMaterialReqToOsr(MaterialReqToOsrDto entity)
        {
            using var ts = _DbContext.Database.BeginTransaction();

            var model = new MaterialReqToOsr()
            {
                Id = 0,
                MaterialReqDetailId = entity.MaterialReqDetailId,
                OnsiteStockRecordId = entity.OnsiteStockRecordId
            };

            _DbContext.MaterialReqToOsr.Add(model);
            _DbContext.SaveChanges();
            ts.Commit();

            return model.Id;
        }

        public void UpdateMaterialReqToOsr(MaterialReqToOsrDto entity)
        {
            var model = _DbContext.MaterialReqToOsr.Find(entity.Id)
                ?? throw new BusinessException("Service.MaterialReqToOsr_RecordNotExist");

            model.MaterialReqDetailId = entity.MaterialReqDetailId;
            model.OnsiteStockRecordId = entity.OnsiteStockRecordId;
            _DbContext.SaveChanges();
        }

        public void DeleteMaterialReqToOsrByID(int id)
        {
            var model = _DbContext.MaterialReqToOsr.Find(id)
                ?? throw new BusinessException("Service.MaterialReqToOsr_RecordNotExist");

            _DbContext.MaterialReqToOsr.Remove(model);
            _DbContext.SaveChanges();
        }

        public MaterialReqToOsrDto GetMaterialReqToOsrByID(int id)
        {
            var model = _DbContext.MaterialReqToOsr.AsNoTracking().FirstOrDefault(a => a.Id == id)
                ?? throw new BusinessException("Service.MaterialReqToOsr_RecordNotExist");

            return new MaterialReqToOsrDto
            {
                Id = model.Id,
                MaterialReqDetailId = model.MaterialReqDetailId,
                OnsiteStockRecordId = model.OnsiteStockRecordId
            };
        }

        public QueryResult<MaterialReqToOsrDto> GetMaterialReqToOsrList(QueryCondition queryCondition)
        {
            var query = from p in _DbContext.MaterialReqToOsr.AsNoTracking()
                        select new MaterialReqToOsrDto
                        {
                            Id = p.Id,
                            MaterialReqDetailId = p.MaterialReqDetailId,
                            OnsiteStockRecordId = p.OnsiteStockRecordId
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
                ?? throw new BusinessException("Service.OnsiteStockRecord_RecordNotExist");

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
                ?? throw new BusinessException("Service.OnsiteStockRecord_RecordNotExist");

            // 删除相关的关联记录
            _DbContext.MaterialReqToOsr.RemoveRange(_DbContext.MaterialReqToOsr.Where(a => a.OnsiteStockRecordId == id));
            _DbContext.SaveChanges();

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
                            StorageUnitCode = su.StorageUnitCode,
                            StorageUnitName = su.StorageUnitName,
                            OpUserName = u != null ? u.UserName : ""
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("Service.OnsiteStockRecord_RecordNotExist");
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
                            StorageUnitCode = su.StorageUnitCode,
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
                ?? throw new BusinessException("Service.OnsiteStorageMateriaDef_RecordNotExist");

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
                ?? throw new BusinessException("Service.OnsiteStorageMateriaDef_RecordNotExist");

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
                            StorageUnitCode = su.StorageUnitCode,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("Service.OnsiteStorageMateriaDef_RecordNotExist");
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
                            StorageUnitCode = su.StorageUnitCode,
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
                ?? throw new BusinessException("Service.OnsiteStorageZone_RecordNotExist");

            model.StorageZoneId = entity.StorageZoneId;
            model.IsShared = entity.IsShared;
            model.WorkCenterId = entity.WorkCenterId;
            _DbContext.SaveChanges();
        }

        public void DeleteOnsiteStorageZoneByID(int id)
        {
            var model = _DbContext.OnsiteStorageZone.Find(id)
                ?? throw new BusinessException("Service.OnsiteStorageZone_RecordNotExist");

            _DbContext.OnsiteStorageZone.Remove(model);
            _DbContext.SaveChanges();
        }

        public OnsiteStorageZoneDto GetOnsiteStorageZoneByID(int id)
        {
            var model = _DbContext.OnsiteStorageZone.AsNoTracking().FirstOrDefault(a => a.OnsiteStorageZoneId == id)
                ?? throw new BusinessException("Service.OnsiteStorageZone_RecordNotExist");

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
                ?? throw new BusinessException("Service.OnsiteCurrentStock_RecordNotExist");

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
                ?? throw new BusinessException("Service.OnsiteCurrentStock_RecordNotExist");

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
                            StorageUnitCode = su.StorageUnitCode,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("Service.OnsiteCurrentStock_RecordNotExist");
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
                            StorageUnitCode = su.StorageUnitCode,
                            StorageUnitName = su.StorageUnitName,
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion
    }
}
